using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using SMARTPOS.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace SMARTPOS.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private decimal _todaySales = 0;

        [ObservableProperty]
        private int _todayTransactions = 0;

        [ObservableProperty]
        private List<Product> _topProducts = new();

        [ObservableProperty]
        private List<Product> _lowStockProducts = new();

        [ObservableProperty]
        private DateTime _currentDate = DateTime.Now;

        public DashboardViewModel()
        {
            _context = DatabaseService.Context;
            Title = "Dashboard";
            _ = LoadDashboardDataAsync();
        }

        private async Task LoadDashboardDataAsync()
        {
            await ExecuteWithLoadingAsync(async () =>
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                // Get today's sales
                var todaySalesData = await _context.Sales
                    .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow)
                    .ToListAsync();

                TodaySales = todaySalesData.Sum(s => s.Total);
                TodayTransactions = todaySalesData.Count;

                // Get top selling products (last 7 days)
                var sevenDaysAgo = DateTime.Today.AddDays(-7);
                var topProductIds = await _context.SaleItems
                    .Join(_context.Sales.Where(s => s.SaleDate >= sevenDaysAgo),
                          si => si.SaleId,
                          s => s.Id,
                          (si, s) => new { si.ProductId, si.Quantity })
                    .GroupBy(x => x.ProductId)
                    .Select(g => new { ProductId = g.Key, TotalQuantity = g.Sum(x => x.Quantity) })
                    .OrderByDescending(x => x.TotalQuantity)
                    .Take(5)
                    .ToListAsync();

                var topProductIdsList = topProductIds.Select(x => x.ProductId).ToList();
                TopProducts = await _context.Products
                    .Where(p => topProductIdsList.Contains(p.Id))
                    .ToListAsync();

                // Get low stock products
                LowStockProducts = await _context.Products
                    .Where(p => p.StockQuantity <= p.LowStockThreshold && p.IsActive)
                    .OrderBy(p => p.StockQuantity)
                    .Take(10)
                    .ToListAsync();

                SetStatus("Dashboard loaded successfully");
            }, "Loading dashboard data...");
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            await LoadDashboardDataAsync();
        }

        [RelayCommand]
        private void NavigateToPOS()
        {
            // TODO: Navigate to POS screen
            SetStatus("Navigating to Point of Sale...");
        }

        [RelayCommand]
        private void NavigateToProducts()
        {
            // TODO: Navigate to Products screen
            SetStatus("Navigating to Products...");
        }

        [RelayCommand]
        private void NavigateToReports()
        {
            // TODO: Navigate to Reports screen
            SetStatus("Navigating to Reports...");
        }
    }
}
