using System.Windows;
using SMARTPOS.ViewModels;

namespace SMARTPOS.Views
{
    public partial class SimpleAddCategoryDialog : Window
    {
        public SimpleAddCategoryDialog()
        {
            try
            {
                InitializeComponent();
                
                // Create and set ViewModel
                var viewModel = new SimpleAddCategoryViewModel();
                DataContext = viewModel;
                
                // Set dialog reference for ViewModel
                viewModel.SetDialog(this);
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing dialog: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
