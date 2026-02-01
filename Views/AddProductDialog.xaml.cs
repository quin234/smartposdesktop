using System.Windows;

namespace SMARTPOS.Views
{
    public partial class AddProductDialog : Window
    {
        public AddProductDialog(ViewModels.AddProductViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
