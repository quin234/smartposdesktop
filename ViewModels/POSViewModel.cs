using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using SMARTPOS.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SMARTPOS.ViewModels
{
    public partial class POSViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<CartItem> _cartItems = new();

        [ObservableProperty]
        private string _barcodeInput = string.Empty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private List<Product> _searchResults = new();

        [ObservableProperty]
        private Product _selectedSearchResult;

        [ObservableProperty]
        private bool _showSearchResults = false;

        [ObservableProperty]
        private decimal _subtotal = 0;

        [ObservableProperty]
        private decimal _tax = 0;

        [ObservableProperty]
        private decimal _discount = 0;

        [ObservableProperty]
        private decimal _total = 0;

        [ObservableProperty]
        private PaymentMethod _selectedPaymentMethod = PaymentMethod.Cash;

        [ObservableProperty]
        private string _customerName = string.Empty;

        [ObservableProperty]
        private string _customerPhone = string.Empty;

        [ObservableProperty]
        private decimal _cashReceived = 0;

        [ObservableProperty]
        private decimal _change = 0;

        [ObservableProperty]
        private decimal _amountReceived = 0;

        [ObservableProperty]
        private decimal _balance = 0;

        public POSViewModel()
        {
            _context = DatabaseService.Context;
            Title = "Point of Sale";
            _ = LoadProductsAsync();
        }

        public static PaymentMethod[] PaymentMethodValues => Enum.GetValues<PaymentMethod>();

        private async Task LoadProductsAsync()
        {
            await ExecuteWithLoadingAsync(async () =>
            {
                SearchResults = await _context.Products
                    .Where(p => p.IsActive && p.StockQuantity > 0)
                    .OrderBy(p => p.Name)
                    .Take(50)
                    .ToListAsync();
            }, "Loading products...");
        }

        partial void OnAmountReceivedChanged(decimal value)
        {
            CalculateBalance();
        }

        partial void OnSubtotalChanged(decimal value)
        {
            CalculateBalance();
        }

        private void CalculateBalance()
        {
            Balance = AmountReceived - Subtotal;
        }

        partial void OnBarcodeInputChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;

            // Auto-add product when barcode is entered (assuming 13-digit barcode)
            if (value.Length >= 8)
            {
                _ = Task.Run(async () =>
                {
                    await Task.Delay(500); // Small delay to allow full barcode scan
                    if (!string.IsNullOrWhiteSpace(BarcodeInput))
                    {
                        await AddProductByBarcodeAsync(BarcodeInput);
                    }
                });
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            _ = Task.Run(async () =>
            {
                await Task.Delay(200); // Faster debounce for dropdown
                await SearchProductsAsync();
            });
        }

        private async Task SearchProductsAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    SearchResults = new List<Product>();
                    ShowSearchResults = false;
                    return;
                }

                // Force fresh query from database
                var query = _context.Products
                    .Where(p => p.IsActive && p.StockQuantity > 0);

                query = query.Where(p => 
                    p.Name.Contains(SearchText) || 
                    p.Barcode.Contains(SearchText) ||
                    p.Category.Contains(SearchText));

                var results = await query
                    .OrderBy(p => p.Name)
                    .Take(20)
                    .ToListAsync();

                SearchResults = results;
                ShowSearchResults = results.Any();
                
                System.Diagnostics.Debug.WriteLine($"POS Search: '{SearchText}' found {results.Count} products");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error searching products: {ex.Message}");
                SearchResults = new List<Product>();
                ShowSearchResults = false;
            }
        }

        [RelayCommand]
        private void AddSelectedProduct()
        {
            if (SelectedSearchResult != null)
            {
                AddToCart(SelectedSearchResult);
                SearchText = string.Empty;
                ShowSearchResults = false;
                SelectedSearchResult = null;
            }
        }

        [RelayCommand]
        private async Task AddProductByBarcodeAsync(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode)) return;

            await ExecuteWithLoadingAsync(async () =>
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive && p.StockQuantity > 0);

                if (product != null)
                {
                    AddToCart(product);
                    BarcodeInput = string.Empty;
                }
                else
                {
                    SetStatus($"Product with barcode {barcode} not found", true);
                }
            });
        }

        [RelayCommand]
        private void AddToCart(Product product)
        {
            if (product == null || product.StockQuantity <= 0)
            {
                SetStatus("Product is out of stock", true);
                return;
            }

            var existingItem = CartItems.FirstOrDefault(item => item.Product.Id == product.Id);
            
            if (existingItem != null)
            {
                if (existingItem.Quantity < product.StockQuantity)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    SetStatus("Not enough stock available", true);
                    return;
                }
            }
            else
            {
                CartItems.Add(new CartItem(product, 1));
            }

            CalculateTotals();
            SetStatus($"{product.Name} added to cart");
        }

        [RelayCommand]
        private void UpdateQuantity(object parameter)
        {
            if (parameter is CartItem item)
            {
                UpdateQuantity(item, "increase");
            }
            else if (parameter is System.Windows.Controls.Button button && button.Tag is CartItem taggedItem)
            {
                string action = button.Content.ToString() == "+" ? "increase" : "decrease";
                UpdateQuantity(taggedItem, action);
            }
        }

        private void UpdateQuantity(CartItem item, string action)
        {
            if (item == null) return;

            int newQuantity = item.Quantity;
            
            if (action == "increase")
                newQuantity++;
            else if (action == "decrease")
                newQuantity--;

            if (newQuantity <= 0)
            {
                CartItems.Remove(item);
            }
            else if (newQuantity <= item.Product.StockQuantity)
            {
                item.Quantity = newQuantity;
            }
            else
            {
                SetStatus("Not enough stock available", true);
                return;
            }

            CalculateTotals();
        }

        [RelayCommand]
        private void RemoveFromCart(CartItem item)
        {
            if (item != null)
            {
                CartItems.Remove(item);
                CalculateTotals();
            }
        }

        [RelayCommand]
        private void ClearCart()
        {
            CartItems.Clear();
            CalculateTotals();
            CustomerName = string.Empty;
            CustomerPhone = string.Empty;
            CashReceived = 0;
            Change = 0;
            SetStatus("Cart cleared");
        }

        private void CalculateTotals()
        {
            Subtotal = CartItems.Sum(item => item.TotalPrice);
            Tax = Subtotal * 0.1m; // 10% tax
            Total = Subtotal + Tax - Discount;
            
            if (CashReceived > 0)
            {
                Change = CashReceived - Total;
            }
        }

        partial void OnDiscountChanged(decimal value)
        {
            CalculateTotals();
        }

        partial void OnCashReceivedChanged(decimal value)
        {
            Change = value - Total;
        }

        [RelayCommand]
        private async Task CompleteSaleAsync()
        {
            if (CartItems.Count == 0)
            {
                SetStatus("Cart is empty", true);
                return;
            }

            if (CashReceived < Total && SelectedPaymentMethod == PaymentMethod.Cash)
            {
                SetStatus("Insufficient cash received", true);
                return;
            }

            await ExecuteWithLoadingAsync(async () =>
            {
                var sale = new Sale
                {
                    SaleDate = DateTime.Now,
                    Subtotal = Subtotal,
                    Tax = Tax,
                    Discount = Discount,
                    Total = Total,
                    PaymentMethod = SelectedPaymentMethod,
                    CashierId = SessionService.CurrentUser!.Id,
                    ReceiptNumber = GenerateReceiptNumber(),
                    CustomerName = string.IsNullOrWhiteSpace(CustomerName) ? null : CustomerName,
                    CustomerPhone = string.IsNullOrWhiteSpace(CustomerPhone) ? null : CustomerPhone,
                    IsCompleted = true,
                    CreatedAt = DateTime.Now
                };

                // Add sale items
                foreach (var cartItem in CartItems)
                {
                    sale.SaleItems.Add(new SaleItem
                    {
                        ProductId = cartItem.Product.Id,
                        ProductName = cartItem.Product.Name,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice,
                        TotalPrice = cartItem.TotalPrice
                    });

                    // Update stock
                    var product = await _context.Products.FindAsync(cartItem.Product.Id);
                    if (product != null)
                    {
                        product.StockQuantity -= cartItem.Quantity;
                        product.UpdatedAt = DateTime.Now;
                    }
                }

                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();

                SetStatus($"Sale completed! Receipt: {sale.ReceiptNumber}");
                
                // Clear cart after successful sale
                ClearCart();
            }, "Processing sale...");
        }

        private string GenerateReceiptNumber()
        {
            return $"RPT{DateTime.Now:yyyyMMddHHmmss}";
        }

        [RelayCommand]
        private async Task SaveSaleAsync()
        {
            if (CartItems.Count == 0)
            {
                SetStatus("Cart is empty. Add products first.", true);
                return;
            }

            if (AmountReceived < Subtotal)
            {
                SetStatus("Amount received is insufficient. Please enter a valid amount.", true);
                return;
            }

            await ExecuteWithLoadingAsync(async () =>
            {
                var sale = new Sale
                {
                    SaleDate = DateTime.Now,
                    Subtotal = Subtotal,
                    Tax = Tax,
                    Discount = Discount,
                    Total = Total,
                    PaymentMethod = PaymentMethod.Cash, // Default to cash
                    CashierId = SessionService.CurrentUser.Id,
                    ReceiptNumber = GenerateReceiptNumber(),
                    IsCompleted = true,
                    CreatedAt = DateTime.Now
                };

                // Add sale items
                foreach (var cartItem in CartItems)
                {
                    sale.SaleItems.Add(new SaleItem
                    {
                        ProductId = cartItem.Product.Id,
                        ProductName = cartItem.Product.Name,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice,
                        TotalPrice = cartItem.TotalPrice
                    });

                    // Update stock
                    var product = await _context.Products.FindAsync(cartItem.Product.Id);
                    if (product != null)
                    {
                        product.StockQuantity -= cartItem.Quantity;
                        product.UpdatedAt = DateTime.Now;
                    }
                }

                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();

                // Generate and print receipt
                await ReceiptService.PrintReceiptAsync(sale, sale.SaleItems.ToList());

                SetStatus($"Sale completed! Receipt: {sale.ReceiptNumber}");
                
                // Clear cart after successful sale
                ClearCart();
                AmountReceived = 0; // Reset amount received
            }, "Processing sale...");
        }

        [RelayCommand]
        private async Task RefreshProductsAsync()
        {
            await LoadProductsAsync();
        }

        [RelayCommand]
        private void FocusBarcode()
        {
            // This will be handled in the view
            SetStatus("Barcode input focused");
        }

        [RelayCommand]
        private void FocusSearch()
        {
            // This will be handled in the view
            SetStatus("Search input focused");
        }

        [RelayCommand]
        private async Task AddByBarcodeAsync()
        {
            if (!string.IsNullOrWhiteSpace(BarcodeInput))
            {
                await AddProductByBarcodeAsync(BarcodeInput);
            }
        }

        [RelayCommand]
        private void SelectNextProduct()
        {
            // TODO: Implement product selection navigation
            SetStatus("Next product selected");
        }

        [RelayCommand]
        private void SelectPreviousProduct()
        {
            // TODO: Implement product selection navigation
            SetStatus("Previous product selected");
        }
    }
}
