using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using SMARTPOS.Services;
using System.Windows;
using System.Threading.Tasks;
using System.Linq;

namespace SMARTPOS.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private bool _rememberMe;

        [ObservableProperty]
        private bool _isLoading;

        public LoginViewModel()
        {
            _authService = new AuthService();
            Title = "SMARTPOS - Login";
        }

        [RelayCommand]
        private async Task LoginAsync(object? passwordBox)
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                SetStatus("Please enter username", true);
                return;
            }

            string password = "";
            if (passwordBox is System.Windows.Controls.PasswordBox pwBox)
            {
                password = pwBox.Password;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                SetStatus("Please enter password", true);
                return;
            }

            await ExecuteWithLoadingAsync(async () =>
            {
                var user = await _authService.AuthenticateAsync(Username, password);
                
                if (user != null)
                {
                    SetStatus($"Welcome, {user.FullName}!");
                    
                    // Store current user session
                    SessionService.CurrentUser = user;
                    
                    if (RememberMe)
                    {
                        // Save credentials for next time (in a real app, use secure storage)
                        // Properties.Settings.Default.Username = Username;
                        // Properties.Settings.Default.Save();
                    }

                    // Navigate to main window
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    
                    // Close login window
                    Application.Current.Windows.OfType<Window>()
                        .FirstOrDefault(w => w is LoginWindow)?.Close();
                }
                else
                {
                    SetStatus("Invalid username or password", true);
                }
            }, "Authenticating...");
        }

        [RelayCommand]
        private void Exit()
        {
            Application.Current.Shutdown();
        }

        partial void OnUsernameChanged(string value)
        {
            StatusMessage = string.Empty;
        }
    }
}
