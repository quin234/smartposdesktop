using System.Windows;
using SMARTPOS.ViewModels;

namespace SMARTPOS
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
        }
    }
}
