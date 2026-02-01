using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using SMARTPOS.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.IO;

namespace SMARTPOS.ViewModels
{
    public partial class SettingsViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private string _shopName = "SMART POS";

        [ObservableProperty]
        private string _shopAddress = "";

        [ObservableProperty]
        private string _shopPhone = "";

        [ObservableProperty]
        private string _shopEmail = "";

        [ObservableProperty]
        private string _receiptFooter = "Thank you for shopping with us!";

        [ObservableProperty]
        private decimal _taxRate = 0;

        [ObservableProperty]
        private string _currency = "USD ($)";

        [ObservableProperty]
        private bool _taxIncluded = false;

        [ObservableProperty]
        private bool _enableDiscount = true;

        [ObservableProperty]
        private bool _barcodeAutoScan = true;

        [ObservableProperty]
        private string _barcodePrefix = string.Empty;

        [ObservableProperty]
        private string _barcodeSuffix = string.Empty;

        [ObservableProperty]
        private int _barcodeMinLength = 8;

        [ObservableProperty]
        private int _barcodeMaxLength = 13;

        [ObservableProperty]
        private bool _barcodeAutoFocus = true;

        [ObservableProperty]
        private ObservableCollection<User> _users = new();

        public SettingsViewModel()
        {
            _context = DatabaseService.Context;
            Title = "Settings";
            _ = LoadSettingsAsync();
            _ = LoadUsersAsync();
        }

        [RelayCommand]
        private async Task SaveSettingsAsync()
        {
            await ExecuteWithLoadingAsync(async () =>
            {
                // Save settings to database or config file
                // For now, just show success message
                SetStatus("Settings saved successfully");
            }, "Saving settings...");
        }

        [RelayCommand]
        private async Task AddUserAsync()
        {
            // TODO: Show add user dialog
            SetStatus("Add user dialog not implemented yet");
        }

        [RelayCommand]
        private async Task EditUserAsync(User user)
        {
            // TODO: Show edit user dialog
            SetStatus($"Edit user {user.Username} dialog not implemented yet");
        }

        [RelayCommand]
        private async Task DeleteUserAsync(User user)
        {
            if (user.Username == "admin")
            {
                SetStatus("Cannot delete admin user", true);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete user {user.Username}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                await ExecuteWithLoadingAsync(async () =>
                {
                    user.IsActive = false;
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                    await LoadUsersAsync();
                    SetStatus($"User {user.Username} deleted successfully");
                }, "Deleting user...");
            }
        }

        [RelayCommand]
        private async Task BackupDatabaseAsync()
        {
            try
            {
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "SQLite files (*.db)|*.db",
                    FileName = $"SMARTPOS_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    await ExecuteWithLoadingAsync(async () =>
                    {
                        var dbPath = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                            "SMARTPOS",
                            "smartpos.db");

                        File.Copy(dbPath, saveFileDialog.FileName, true);
                        SetStatus($"Database backed up to {saveFileDialog.FileName}");
                    }, "Backing up database...");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error backing up database: {ex.Message}", true);
            }
        }

        [RelayCommand]
        private async Task RestoreDatabaseAsync()
        {
            try
            {
                var openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Filter = "SQLite files (*.db)|*.db"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    var result = MessageBox.Show(
                        "Restoring a database will overwrite all current data. Are you sure?",
                        "Confirm Restore",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        await ExecuteWithLoadingAsync(async () =>
                        {
                            var dbPath = Path.Combine(
                                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                "SMARTPOS",
                                "smartpos.db");

                            File.Copy(openFileDialog.FileName, dbPath, true);
                            
                            // Restart the application to reload the database
                            MessageBox.Show(
                                "Database restored successfully. Please restart the application.",
                                "Restore Complete",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                        }, "Restoring database...");
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error restoring database: {ex.Message}", true);
            }
        }

        private async Task LoadSettingsAsync()
        {
            // Load settings from database or config file
            // For now, use default values
            await Task.CompletedTask;
        }

        private async Task LoadUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
    }
}
