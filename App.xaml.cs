using System;
using System.Windows;
using SMARTPOS.Services;

namespace SMARTPOS
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Add global exception handling
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            
            base.OnStartup(e);
            
            // Initialize database
            DatabaseService.Initialize();
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"DispatcherUnhandledException: {e.Exception}");
            System.Diagnostics.Debug.WriteLine($"Exception Message: {e.Exception.Message}");
            System.Diagnostics.Debug.WriteLine($"Exception Stack Trace: {e.Exception.StackTrace}");
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UnhandledException: {ex}");
                System.Diagnostics.Debug.WriteLine($"Exception Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Exception Stack Trace: {ex.StackTrace}");
            }
        }
    }
}
