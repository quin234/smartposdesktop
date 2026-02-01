using Microsoft.EntityFrameworkCore;
using SMARTPOS.Models;
using System.Threading.Tasks;
using System.IO;
using System;
using System.Linq;
using BCrypt.Net;

namespace SMARTPOS.Services
{
    public static class DatabaseService
    {
        private static AppDbContext? _context;

        public static AppDbContext Context
        {
            get
            {
                if (_context == null)
                {
                    Initialize();
                }
                return _context!;
            }
        }

        public static void Initialize()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SMARTPOS",
                "smartpos.db"
            );

            var directory = Path.GetDirectoryName(dbPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            optionsBuilder.UseSqlite($"Data Source={dbPath}");

            _context = new AppDbContext(optionsBuilder.Options);

            // Ensure database is created and all tables are properly created
            _context.Database.EnsureCreated();
            
            // Double-check that Categories table exists by trying to access it
            try
            {
                _context.Categories.Count();
            }
            catch
            {
                // If Categories table doesn't exist, recreate database
                _context.Database.EnsureDeleted();
                _context.Database.EnsureCreated();
            }

            // Seed initial data if needed
            SeedInitialData();
        }

        private static void SeedInitialData()
        {
            try
            {
                // Check if admin user exists
                if (!_context.Users.Any())
                {
                    var adminUser = new User
                    {
                        Username = "admin",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                        Role = UserRole.Admin,
                        FullName = "System Administrator",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    _context.Users.Add(adminUser);
                    _context.SaveChanges();
                }

                // Add sample categories if none exist
                if (!_context.Categories.Any())
                {
                    var sampleCategories = new[]
                    {
                        new Category
                        {
                            Name = "General",
                            Description = "General products and items",
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        },
                        new Category
                        {
                            Name = "Electronics",
                            Description = "Electronic devices and accessories",
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        },
                        new Category
                        {
                            Name = "Food & Beverages",
                            Description = "Food items and drinks",
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        },
                        new Category
                        {
                            Name = "Office Supplies",
                            Description = "Office and stationery items",
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        }
                    };

                    _context.Categories.AddRange(sampleCategories);
                    _context.SaveChanges();
                }

                // Add sample products if no products exist
                if (!_context.Products.Any())
                {
                    var generalCategory = _context.Categories.FirstOrDefault(c => c.Name == "General");
                    var sampleProducts = new[]
                    {
                        new Product
                        {
                            Name = "Sample Product 1",
                            Barcode = "100001",
                            Category = generalCategory?.Name ?? "General",
                            BuyingPrice = 10.00m,
                            SellingPrice = 15.00m,
                            StockQuantity = 100,
                            LowStockThreshold = 10,
                            Description = "Sample product for testing",
                            IsActive = true,
                            CreatedAt = DateTime.Now
                        },
                        new Product
                        {
                            Name = "Sample Product 2",
                            Barcode = "100002",
                            Category = generalCategory?.Name ?? "General",
                            BuyingPrice = 20.00m,
                            SellingPrice = 30.00m,
                            StockQuantity = 50,
                            LowStockThreshold = 5,
                            Description = "Another sample product",
                            IsActive = true,
                            CreatedAt = DateTime.Now
                        }
                    };

                    _context.Products.AddRange(sampleProducts);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Log error but don't throw - app should still start
                System.Diagnostics.Debug.WriteLine($"Error seeding initial data: {ex.Message}");
            }
        }

        public static async Task<bool> TestConnectionAsync()
        {
            try
            {
                await Context.Database.CanConnectAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static string GetDatabasePath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SMARTPOS",
                "smartpos.db"
            );
        }

        public static async Task BackupDatabaseAsync(string backupPath)
        {
            var sourcePath = GetDatabasePath();
            await Task.Run(() => File.Copy(sourcePath, backupPath, true));
        }

        public static async Task RestoreDatabaseAsync(string backupPath)
        {
            var targetPath = GetDatabasePath();
            await Task.Run(() => File.Copy(backupPath, targetPath, true));
            
            // Reinitialize context after restore
            _context?.Dispose();
            Initialize();
        }
    }
}
