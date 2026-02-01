using System;
using System.Windows;
using SMARTPOS.Services;
using SMARTPOS.Views;
using SMARTPOS.Models;
using System.Windows.Controls;

namespace SMARTPOS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            
            // Navigate to dashboard by default
            NavigateToPage("Dashboard");
        }

        public bool IsAdmin => SessionService.IsAdmin;
        public bool IsOwner => SessionService.CurrentUser?.Role == UserRole.Admin || SessionService.IsAdmin;

        private void Navigation_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is string page)
            {
                NavigateToPage(page);
            }
        }

        private void NavigateToPage(string page)
        {
            switch (page)
            {
                case "Dashboard":
                    MainContentFrame.Content = new DashboardView
                    {
                        DataContext = new ViewModels.DashboardViewModel()
                    };
                    break;
                case "POS":
                    MainContentFrame.Content = new POSView
                    {
                        DataContext = new ViewModels.POSViewModel()
                    };
                    break;
                case "Products":
                    try
                    {
                        MainContentFrame.Content = new SimpleProductsView
                        {
                            DataContext = new ViewModels.ProductsViewModel()
                        };
                    }
                    catch (Exception ex)
                    {
                        MainContentFrame.Content = new TextBlock 
                        { 
                            Text = $"Error loading Products: {ex.Message}", 
                            FontSize = 16, 
                            HorizontalAlignment = HorizontalAlignment.Center, 
                            VerticalAlignment = VerticalAlignment.Center,
                            TextWrapping = TextWrapping.Wrap,
                            Margin = new Thickness(20)
                        };
                    }
                    break;
                case "Sales":
                    // TODO: Navigate to Sales page
                    MainContentFrame.Content = new TextBlock { Text = "Sales - Coming Soon", FontSize = 24, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                    break;
                case "Reports":
                    MainContentFrame.Content = new ReportsView
                    {
                        DataContext = new ViewModels.ReportsViewModel()
                    };
                    break;
                case "Settings":
                    MainContentFrame.Content = new SettingsView
                    {
                        DataContext = new ViewModels.SettingsViewModel()
                    };
                    break;
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            SessionService.Logout();
            
            // Open login window
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            
            // Close main window
            this.Close();
        }
    }
}
