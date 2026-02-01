using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System;

namespace SMARTPOS.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _title = string.Empty;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        protected void SetStatus(string message, bool isError = false)
        {
            StatusMessage = message;
            System.Diagnostics.Debug.WriteLine($"Status: {message}");
        }

        protected async Task ExecuteWithLoadingAsync(Func<Task> action, string loadingMessage = "Loading...")
        {
            try
            {
                IsBusy = true;
                SetStatus(loadingMessage);
                await action();
                SetStatus("Ready");
            }
            catch (Exception ex)
            {
                SetStatus($"Error: {ex.Message}", true);
                System.Diagnostics.Debug.WriteLine($"Error: {ex}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
