using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using System;
using System.Threading.Tasks;
using System.Windows.Media;

namespace SMARTPOS.ViewModels
{
    public partial class EditableProduct : ObservableObject
    {
        private readonly Product _originalProduct;
        private readonly ProductsViewModel _parentViewModel;

        public EditableProduct(Product product, ProductsViewModel parentViewModel)
        {
            _originalProduct = product;
            _parentViewModel = parentViewModel;
            
            // Copy properties
            Id = product.Id;
            Name = product.Name;
            Barcode = product.Barcode;
            Category = product.Category;
            BuyingPrice = product.BuyingPrice;
            SellingPrice = product.SellingPrice;
            StockQuantity = product.StockQuantity;
            IsActive = product.IsActive;
            
            IsEditing = false;
        }

        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _barcode = string.Empty;

        [ObservableProperty]
        private string _category = string.Empty;

        [ObservableProperty]
        private decimal _buyingPrice;

        [ObservableProperty]
        private decimal _sellingPrice;

        [ObservableProperty]
        private int _stockQuantity;

        [ObservableProperty]
        private bool _isActive;

        [ObservableProperty]
        private bool _isEditing;

        // Computed properties for UI
        public string StockStatus => StockQuantity switch
        {
            0 => "Out of Stock",
            < 10 => "Low Stock",
            _ => "In Stock"
        };

        public Brush StockLevelColor => StockQuantity switch
        {
            0 => new SolidColorBrush(Colors.Red),
            < 10 => new SolidColorBrush(Colors.Orange),
            _ => new SolidColorBrush(Colors.Green)
        };

        public string StatusText => IsActive ? "Active" : "Inactive";
        public Brush StatusColor => IsActive ? 
            new SolidColorBrush(Colors.Green) : 
            new SolidColorBrush(Colors.Gray);

        [RelayCommand]
        public void Edit()
        {
            IsEditing = true;
        }

        [RelayCommand]
        private void Save()
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    // Update original product
                    _originalProduct.Name = Name;
                    _originalProduct.Barcode = Barcode;
                    _originalProduct.Category = Category;
                    _originalProduct.BuyingPrice = BuyingPrice;
                    _originalProduct.SellingPrice = SellingPrice;
                    _originalProduct.StockQuantity = StockQuantity;
                    _originalProduct.IsActive = IsActive;
                    _originalProduct.UpdatedAt = DateTime.Now;

                    await _parentViewModel.UpdateProductAsync(_originalProduct);
                    IsEditing = false;
                }
                catch (Exception ex)
                {
                    // Handle error
                    System.Diagnostics.Debug.WriteLine($"Error saving product: {ex.Message}");
                }
            });
        }

        [RelayCommand]
        private void Cancel()
        {
            // Revert changes
            Name = _originalProduct.Name;
            Barcode = _originalProduct.Barcode;
            Category = _originalProduct.Category;
            BuyingPrice = _originalProduct.BuyingPrice;
            SellingPrice = _originalProduct.SellingPrice;
            StockQuantity = _originalProduct.StockQuantity;
            IsActive = _originalProduct.IsActive;
            
            IsEditing = false;
        }

        [RelayCommand]
        private void Delete()
        {
            _ = Task.Run(async () =>
            {
                await _parentViewModel.DeleteProductAsync(_originalProduct);
            });
        }

        public Product ToProduct()
        {
            return _originalProduct;
        }
    }
}
