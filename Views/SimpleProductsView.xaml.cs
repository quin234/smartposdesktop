using System.Windows.Controls;
using SMARTPOS.ViewModels;

namespace SMARTPOS.Views
{
    public partial class SimpleProductsView : UserControl
    {
        public SimpleProductsView()
        {
            try
            {
                InitializeComponent();
                
                // Test basic initialization
                System.Diagnostics.Debug.WriteLine("SimpleProductsView initialized successfully");
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing SimpleProductsView: {ex.Message}\n\nStack Trace: {ex.StackTrace}", 
                    "SimpleProductsView Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
