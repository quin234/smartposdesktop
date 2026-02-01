using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using SMARTPOS.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Windows;

namespace SMARTPOS.ViewModels
{
    public partial class AddProductViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;
        private Window _dialog;

        [ObservableProperty]
        private string _productName = string.Empty;

        [ObservableProperty]
        private string _barcode = string.Empty;

        [ObservableProperty]
        private Models.Category _selectedCategory;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private decimal _buyingPrice = 0;

        [ObservableProperty]
        private decimal _sellingPrice = 0;

        [ObservableProperty]
        private int _stockQuantity = 0;

        [ObservableProperty]
        private int _lowStockThreshold = 10;

        [ObservableProperty]
        private bool _isActive = true;

        [ObservableProperty]
        private ObservableCollection<Models.Category> _categories = new();

        public AddProductViewModel()
        {
            _context = DatabaseService.Context;
            Title = "Add New Product";
            _ = LoadCategoriesAsync();
        }

        public void SetDialog(Window dialog)
        {
            _dialog = dialog;
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _context.Categories
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                Categories.Clear();
                foreach (var category in categories)
                {
                    Categories.Add(category);
                }

                if (Categories.Count > 0)
                {
                    SelectedCategory = Categories.First();
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error loading categories: {ex.Message}", true);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(ProductName))
            {
                SetStatus("Product name is required", true);
                return;
            }

            if (SelectedCategory == null)
            {
                SetStatus("Please select a category", true);
                return;
            }

            if (BuyingPrice < 0 || SellingPrice < 0)
            {
                SetStatus("Prices cannot be negative", true);
                return;
            }

            if (StockQuantity < 0)
            {
                SetStatus("Stock quantity cannot be negative", true);
                return;
            }

            if (SellingPrice < BuyingPrice)
            {
                var result = MessageBox.Show(
                    "Selling price is less than buying price. Do you want to continue?",
                    "Price Warning",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                    return;
            }

            await ExecuteWithLoadingAsync(async () =>
            {
                try
                {
                    // Generate barcode if not provided
                    if (string.IsNullOrWhiteSpace(Barcode))
                    {
                        Barcode = GenerateUniqueBarcode();
                    }
                    else
                    {
                        // Check if barcode already exists
                        var existingBarcode = await _context.Products
                            .FirstOrDefaultAsync(p => p.Barcode == Barcode);
                        
                        if (existingBarcode != null)
                        {
                            SetStatus("Barcode already exists", true);
                            return;
                        }
                    }

                    var newProduct = new Product
                    {
                        Name = ProductName.Trim(),
                        Barcode = Barcode.Trim(),
                        Category = SelectedCategory.Name,
                        Description = Description.Trim(),
                        BuyingPrice = BuyingPrice,
                        SellingPrice = SellingPrice,
                        StockQuantity = StockQuantity,
                        LowStockThreshold = LowStockThreshold,
                        IsActive = IsActive,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };

                    _context.Products.Add(newProduct);
                    await _context.SaveChangesAsync();

                    SetStatus($"Product '{ProductName}' added successfully");
                    
                    // Close dialog with success
                    _dialog.DialogResult = true;
                    _dialog.Close();
                }
                catch (Exception ex)
                {
                    SetStatus($"Error saving product: {ex.Message}", true);
                }
            }, "Saving product...");
        }

        [RelayCommand]
        private void Cancel()
        {
            _dialog.DialogResult = false;
            _dialog.Close();
        }

        private string GenerateUniqueBarcode()
        {
            string barcode;
            int attempts = 0;
            
            do
            {
                barcode = $"PROD{DateTime.Now:yyyyMMddHHmmss}{attempts:D2}";
                attempts++;
                
                if (attempts > 100) // Safety limit
                {
                    barcode = $"PROD{Guid.NewGuid():N}".Substring(0, 12);
                    break;
                }
            }
            while (_context.Products.Any(p => p.Barcode == barcode));

            return barcode;
        }
    }
}
