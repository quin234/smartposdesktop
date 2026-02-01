using System.Windows;
using SMARTPOS.Models;
using SMARTPOS.ViewModels;

namespace SMARTPOS.Views
{
    public partial class SimpleEditProductDialog : Window
    {
        public SimpleEditProductDialog(Product product)
        {
            try
            {
                InitializeComponent();
                
                // Create and set ViewModel
                var viewModel = new SimpleEditProductViewModel(product);
                DataContext = viewModel;
                
                // Set dialog reference for ViewModel
                viewModel.SetDialog(this);
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing edit dialog: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
