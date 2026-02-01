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
    public partial class AddCategoryViewModel : BaseViewModel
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

        public AddCategoryViewModel()
        {
            _context = DatabaseService.Context;
            Title = "Category Management";
            _ = LoadExistingCategoriesAsync();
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
                return;
            }

            if (CategoryName.Trim().Length < 2)
            {
                SetStatus("Category name must be at least 2 characters", true);
                return;
            }

            await ExecuteWithLoadingAsync(async () =>
            {
                try
                {
                    // Check if database is accessible
                    await _context.Database.CanConnectAsync();
                    
                    // Check if category already exists (case-insensitive)
                    var trimmedName = CategoryName.Trim();
                    var existingCategory = await _context.Categories
                        .FirstOrDefaultAsync(c => c.Name.ToLower() == trimmedName.ToLower());
                    
                    if (existingCategory != null)
                    {
                        SetStatus($"Category '{trimmedName}' already exists", true);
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

                    // Add and save to database
                    _context.Categories.Add(newCategory);
                    var rowsAffected = await _context.SaveChangesAsync();

                    if (rowsAffected > 0)
                    {
                        SetStatus($"Category '{trimmedName}' saved successfully!", false);
                        
                        // Clear form for next entry
                        CategoryName = string.Empty;
                        Description = string.Empty;
                        IsActive = true;
                        
                        // Refresh the categories list
                        await LoadExistingCategoriesAsync();
                    }
                    else
                    {
                        SetStatus("No changes were saved to the database", true);
                    }
                }
                catch (DbUpdateException dbEx)
                {
                    SetStatus($"Database error: {dbEx.InnerException?.Message ?? dbEx.Message}", true);
                }
                catch (Exception ex)
                {
                    SetStatus($"Error saving category: {ex.Message}", true);
                }
            }, "Saving category...");
        }

        [RelayCommand]
        private void EditCategory(Category category)
        {
            if (category != null)
            {
                CategoryName = category.Name;
                Description = category.Description ?? string.Empty;
                IsActive = category.IsActive;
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
