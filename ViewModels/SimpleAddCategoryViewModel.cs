using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using SMARTPOS.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Windows;

namespace SMARTPOS.ViewModels
{
    public partial class SimpleAddCategoryViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;
        private Window _dialog;

        [ObservableProperty]
        private string _categoryName = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private bool _isActive = true;

        [ObservableProperty]
        private ObservableCollection<Category> _existingCategories = new();

        public SimpleAddCategoryViewModel()
        {
            try
            {
                _context = DatabaseService.Context;
                Title = "Add New Category";
                _ = LoadExistingCategoriesAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error initializing category dialog: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void SetDialog(Window dialog)
        {
            _dialog = dialog;
        }

        private async Task LoadExistingCategoriesAsync()
        {
            try
            {
                var categories = await _context.Categories
                    .OrderBy(c => c.Name)
                    .ToListAsync();
                
                ExistingCategories = new ObservableCollection<Category>(categories);
            }
            catch (Exception ex)
            {
                SetStatus($"Error loading categories: {ex.Message}", true);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            // Validation
            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                SetStatus("Category name is required", true);
                MessageBox.Show("Category name is required", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CategoryName.Trim().Length < 2)
            {
                SetStatus("Category name must be at least 2 characters", true);
                MessageBox.Show("Category name must be at least 2 characters", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Check if category already exists
                var trimmedName = CategoryName.Trim();
                var existingCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name.ToLower() == trimmedName.ToLower());
                
                if (existingCategory != null)
                {
                    SetStatus($"Category '{trimmedName}' already exists", true);
                    MessageBox.Show($"Category '{trimmedName}' already exists", "Duplicate Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create new category
                var newCategory = new Category
                {
                    Name = trimmedName,
                    Description = Description?.Trim() ?? string.Empty,
                    IsActive = IsActive,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                // Save to database
                _context.Categories.Add(newCategory);
                await _context.SaveChangesAsync();

                SetStatus($"Category '{trimmedName}' saved successfully!", false);
                MessageBox.Show($"Category '{trimmedName}' saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Clear form and refresh list
                CategoryName = string.Empty;
                Description = string.Empty;
                IsActive = true;
                await LoadExistingCategoriesAsync();
            }
            catch (Exception ex)
            {
                SetStatus($"Error saving category: {ex.Message}", true);
                MessageBox.Show($"Error saving category: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            _dialog.DialogResult = false;
            _dialog.Close();
        }
    }
}
