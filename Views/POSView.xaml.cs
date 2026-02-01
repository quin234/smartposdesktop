using System.Windows.Controls;
using System.Windows.Input;
using SMARTPOS.ViewModels;

namespace SMARTPOS.Views
{
    public partial class POSView : UserControl
    {
        private POSViewModel _viewModel;

        public POSView()
        {
            InitializeComponent();
            DataContextChanged += POSView_DataContextChanged;
        }

        private void POSView_DataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
        {
            _viewModel = DataContext as POSViewModel;
        }

        private void ProductCard_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is System.Windows.FrameworkElement element && element.Tag is SMARTPOS.Models.Product product)
            {
                _viewModel?.AddToCartCommand.Execute(product);
            }
        }
    }
}
