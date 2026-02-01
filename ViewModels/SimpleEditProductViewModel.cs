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
    public partial class SimpleEditProductViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;
        private readonly Product _originalProduct;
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

        public SimpleEditProductViewModel(Product product)
        {
            try
            {
                _originalProduct = product;
                _context = DatabaseService.Context;
                Title = "Edit Product";
                
                // Load existing data
                ProductName = product.Name;
                Barcode = product.Barcode;
                Category = product.Category;
                BuyingPrice = product.BuyingPrice;
                SellingPrice = product.SellingPrice;
                StockQuantity = product.StockQuantity;
                LowStockThreshold = product.LowStockThreshold;
                Description = product.Description ?? string.Empty;
                IsActive = product.IsActive;
                
                _ = LoadCategoriesAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing edit product dialog: {ex.Message}", "Error", 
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
                
                // Find and set the current category
                var currentCategory = Categories.FirstOrDefault(c => c.Name == Category);
                if (currentCategory != null)
                {
                    SelectedCategory = currentCategory;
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
                // Check if barcode conflicts with another product
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.Barcode == Barcode.Trim() && p.Id != _originalProduct.Id);
                
                if (existingProduct != null)
                {
                    SetStatus("Another product with this barcode already exists", true);
                    MessageBox.Show("Another product with this barcode already exists", "Duplicate Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Check if name conflicts with another product
                var nameConflict = await _context.Products
                    .FirstOrDefaultAsync(p => p.Name.ToLower() == ProductName.Trim().ToLower() && p.Id != _originalProduct.Id);
                
                if (nameConflict != null)
                {
                    SetStatus("Another product with this name already exists", true);
                    MessageBox.Show("Another product with this name already exists", "Duplicate Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Update the original product
                _originalProduct.Name = ProductName.Trim();
                _originalProduct.Barcode = Barcode.Trim();
                _originalProduct.Category = SelectedCategory.Name;
                _originalProduct.BuyingPrice = BuyingPrice;
                _originalProduct.SellingPrice = SellingPrice;
                _originalProduct.StockQuantity = StockQuantity;
                _originalProduct.LowStockThreshold = LowStockThreshold;
                _originalProduct.Description = Description?.Trim() ?? string.Empty;
                _originalProduct.IsActive = IsActive;

                // Save to database
                await _context.SaveChangesAsync();

                SetStatus($"Product '{ProductName}' updated successfully!", false);
                MessageBox.Show($"Product '{ProductName}' updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Close dialog with success
                _dialog.DialogResult = true;
                _dialog.Close();
            }
            catch (Exception ex)
            {
                SetStatus($"Error updating product: {ex.Message}", true);
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
