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
    public partial class SimpleAddProductViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;
        private Window _dialog;

        [ObservableProperty]
        private string _productName = string.Empty;

        [ObservableProperty]
        private string _barcode = string.Empty;

        [ObservableProperty]
        private string _category = string.Empty;

        [ObservableProperty]
        private decimal _buyingPrice = 0;

        [ObservableProperty]
        private decimal _sellingPrice = 0;

        [ObservableProperty]
        private int _stockQuantity = 0;

        [ObservableProperty]
        private int _lowStockThreshold = 5;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private bool _isActive = true;

        [ObservableProperty]
        private ObservableCollection<Category> _categories = new();

        [ObservableProperty]
        private Category _selectedCategory;

        public SimpleAddProductViewModel()
        {
            try
            {
                _context = DatabaseService.Context;
                Title = "Add New Product";
                _ = LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing product dialog: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
                
                Categories = new ObservableCollection<Category>(categories);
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
            // Validation
            if (string.IsNullOrWhiteSpace(ProductName))
            {
                SetStatus("Product name is required", true);
                MessageBox.Show("Product name is required", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Barcode))
            {
                SetStatus("Barcode is required", true);
                MessageBox.Show("Barcode is required", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedCategory == null)
            {
                SetStatus("Please select a category", true);
                MessageBox.Show("Please select a category", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (BuyingPrice < 0 || SellingPrice < 0)
            {
                SetStatus("Prices must be positive", true);
                MessageBox.Show("Prices must be positive", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (StockQuantity < 0)
            {
                SetStatus("Stock quantity cannot be negative", true);
                MessageBox.Show("Stock quantity cannot be negative", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Check if product already exists
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.Barcode == Barcode.Trim() || 
                                           p.Name.ToLower() == ProductName.Trim().ToLower());
                
                if (existingProduct != null)
                {
                    SetStatus("Product with this barcode or name already exists", true);
                    MessageBox.Show("Product with this barcode or name already exists", "Duplicate Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create new product
                var newProduct = new Product
                {
                    Name = ProductName.Trim(),
                    Barcode = Barcode.Trim(),
                    Category = SelectedCategory.Name,
                    BuyingPrice = BuyingPrice,
                    SellingPrice = SellingPrice,
                    StockQuantity = StockQuantity,
                    LowStockThreshold = LowStockThreshold,
                    Description = Description?.Trim() ?? string.Empty,
                    IsActive = IsActive,
                    CreatedAt = DateTime.Now
                };

                // Save to database
                _context.Products.Add(newProduct);
                await _context.SaveChangesAsync();

                SetStatus($"Product '{ProductName}' saved successfully!", false);
                MessageBox.Show($"Product '{ProductName}' saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Close dialog with success
                _dialog.DialogResult = true;
                _dialog.Close();
            }
            catch (Exception ex)
            {
                SetStatus($"Error saving product: {ex.Message}", true);
                MessageBox.Show($"Error saving product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            _dialog.DialogResult = false;
            _dialog.Close();
        }
    }
}
