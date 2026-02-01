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
using System.Windows;

namespace SMARTPOS.ViewModels
{
    public partial class ProductsViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<Product> _products = new();

        [ObservableProperty]
        private ObservableCollection<Product> _filteredProducts = new();

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _selectedCategory = string.Empty;

        [ObservableProperty]
        private ObservableCollection<Models.Category> _categories = new();

        [ObservableProperty]
        private string _statusMessage = "Ready";

        [ObservableProperty]
        private int _totalProducts;

        public ProductsViewModel()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("ProductsViewModel constructor started");
                
                // Test database connection first
                _context = DatabaseService.Context;
                System.Diagnostics.Debug.WriteLine("Database context created successfully");
                
                Title = "Products Management";
                System.Diagnostics.Debug.WriteLine("Title set successfully");
                
                // Initialize collections to prevent null references
                Products = new ObservableCollection<Product>();
                FilteredProducts = new ObservableCollection<Product>();
                Categories = new ObservableCollection<Models.Category>();
                System.Diagnostics.Debug.WriteLine("Collections initialized successfully");
                
                // Load data
                _ = LoadDataAsync();
                System.Diagnostics.Debug.WriteLine("LoadDataAsync called successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ProductsViewModel constructor error: {ex}");
                System.Windows.MessageBox.Show($"Error initializing ProductsViewModel: {ex.Message}\n\nStack Trace: {ex.StackTrace}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Ensure basic initialization even on error
                Products = new ObservableCollection<Product>();
                FilteredProducts = new ObservableCollection<Product>();
                Categories = new ObservableCollection<Models.Category>();
                Title = "Products Management";
            }
        }

        private async Task LoadDataAsync()
        {
            try
            {
                await ExecuteWithLoadingAsync(async () =>
                {
                    await LoadProductsAsync();
                    await LoadCategoriesAsync();
                    ApplyFilters();
                }, "Loading products...");
            }
            catch (Exception ex)
            {
                SetStatus($"Error loading data: {ex.Message}", true);
                System.Windows.MessageBox.Show($"Error loading products data: {ex.Message}\n\nStack Trace: {ex.StackTrace}", 
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await _context.Products
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                Products.Clear();
                foreach (var product in products)
                {
                    Products.Add(product);
                }
                
                TotalProducts = Products.Count;
                System.Diagnostics.Debug.WriteLine($"Loaded {Products.Count} products successfully");
            }
            catch (Exception ex)
            {
                SetStatus($"Error loading products: {ex.Message}", true);
                System.Windows.MessageBox.Show($"Error loading products from database: {ex.Message}\n\nStack Trace: {ex.StackTrace}", 
                    "Products Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _context.Categories
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                Categories.Clear();
                Categories.Add(new Models.Category { 
                    Id = 0, 
                    Name = "All Products", 
                    Description = "Show all products",
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
                foreach (var category in categories)
                {
                    Categories.Add(category);
                }
                
                // Set default selection
                if (Categories.Count > 0)
                {
                    SelectedCategory = "All Products";
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error loading categories: {ex.Message}", true);
                System.Windows.MessageBox.Show($"Error loading categories from database: {ex.Message}\n\nStack Trace: {ex.StackTrace}", 
                    "Categories Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedCategoryChanged(string value)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = Products.AsEnumerable();

            // Apply category filter
            if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "All Products")
            {
                filtered = filtered.Where(p => p.Category == SelectedCategory);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(SearchText))
            {
                var searchLower = SearchText.ToLower();
                filtered = filtered.Where(p => 
                    p.Name.ToLower().Contains(searchLower) ||
                    p.Barcode.ToLower().Contains(searchLower) ||
                    p.Category.ToLower().Contains(searchLower));
            }

            FilteredProducts.Clear();
            foreach (var product in filtered.OrderBy(p => p.Name))
            {
                FilteredProducts.Add(product);
            }

            TotalProducts = FilteredProducts.Count;
            StatusMessage = $"Showing {TotalProducts} products";
        }

        [RelayCommand]
        private void FilterByCategory(string categoryName)
        {
            SelectedCategory = categoryName;
        }

        [RelayCommand]
        private async Task RefreshProductsAsync()
        {
            await LoadDataAsync();
        }

        [RelayCommand]
        private async Task AddCategoryAsync()
        {
            try
            {
                var dialog = new Views.SimpleAddCategoryDialog();
                
                if (dialog.ShowDialog() == true)
                {
                    // Category was saved successfully, refresh the list
                    await LoadCategoriesAsync();
                    ApplyFilters();
                    SetStatus("Category added successfully");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error opening add category dialog: {ex.Message}", true);
            }
        }

        [RelayCommand]
        private async Task AddProductAsync()
        {
            try
            {
                var dialog = new Views.SimpleAddProductDialog();
                
                if (dialog.ShowDialog() == true)
                {
                    // Product was saved successfully, refresh the list
                    await LoadDataAsync();
                    SetStatus("Product added successfully");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error opening add product dialog: {ex.Message}", true);
            }
        }

        [RelayCommand]
        private async Task EditProductAsync(Product product)
        {
            try
            {
                if (product == null)
                {
                    SetStatus("No product selected for editing", true);
                    return;
                }

                var dialog = new Views.SimpleEditProductDialog(product);
                
                if (dialog.ShowDialog() == true)
                {
                    // Product was updated successfully, refresh the list
                    await LoadDataAsync();
                    SetStatus($"Product '{product.Name}' updated successfully");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error opening edit product dialog: {ex.Message}", true);
            }
        }

        // Public methods called by EditableProduct
        public async Task UpdateProductAsync(Product product)
        {
            await _context.SaveChangesAsync();
            await LoadProductsAsync();
            ApplyFilters();
            SetStatus($"Product '{product.Name}' updated successfully");
        }

        public async Task DeleteProductAsync(Product product)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete '{product.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                await ExecuteWithLoadingAsync(async () =>
                {
                    _context.Products.Remove(product);
                    await _context.SaveChangesAsync();
                    
                    var editableProduct = Products.FirstOrDefault(p => p.Id == product.Id);
                    if (editableProduct != null)
                    {
                        Products.Remove(editableProduct);
                    }
                    
                    ApplyFilters();
                    SetStatus($"Product '{product.Name}' deleted successfully");
                }, "Deleting product...");
            }
        }

        private string GenerateBarcode()
        {
            // Generate a simple barcode (in a real app, you'd use a proper barcode generation system)
            return $"PROD{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}
