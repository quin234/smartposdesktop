using Microsoft.EntityFrameworkCore;
using System.IO;
using System;
using BCrypt.Net;

namespace SMARTPOS.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SMARTPOS",
                "smartpos.db"
            );
            
            // Ensure directory exists
            var directory = Path.GetDirectoryName(dbPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Configure Category
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            // Configure Product
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            // Configure Sale
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Cashier)
                .WithMany()
                .HasForeignKey(s => s.CashierId);

            // Configure SaleItem
            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.Sale)
                .WithMany(s => s.SaleItems)
                .HasForeignKey(si => si.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleItem>()
                .HasOne(si => si.Product)
                .WithMany()
                .HasForeignKey(si => si.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed default admin user and categories
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = UserRole.Admin,
                    FullName = "System Administrator",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "General", Description = "General products", IsActive = true, CreatedAt = DateTime.Now },
                new Category { Id = 2, Name = "Electronics", Description = "Electronic devices", IsActive = true, CreatedAt = DateTime.Now },
                new Category { Id = 3, Name = "Food &amp; Beverages", Description = "Food and drink items", IsActive = true, CreatedAt = DateTime.Now },
                new Category { Id = 4, Name = "Clothing", Description = "Clothing items", IsActive = true, CreatedAt = DateTime.Now },
                new Category { Id = 5, Name = "Home &amp; Garden", Description = "Home and garden supplies", IsActive = true, CreatedAt = DateTime.Now }
            );
        }
    }
}
