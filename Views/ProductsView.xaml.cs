using System.Windows.Controls;
using SMARTPOS.ViewModels;

namespace SMARTPOS.Views
{
    public partial class ProductsView : UserControl
    {
        public ProductsView()
        {
            try
            {
                InitializeComponent();
                
                // Test basic initialization
                System.Diagnostics.Debug.WriteLine("ProductsView initialized successfully");
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing ProductsView: {ex.Message}\n\nStack Trace: {ex.StackTrace}", 
                    "ProductsView Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
