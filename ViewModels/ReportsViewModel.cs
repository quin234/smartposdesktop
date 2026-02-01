using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SMARTPOS.Models;
using SMARTPOS.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.IO;

namespace SMARTPOS.ViewModels
{
    public partial class ReportsViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private DateTime _startDate = DateTime.Today.AddDays(-30);

        [ObservableProperty]
        private DateTime _endDate = DateTime.Today;

        [ObservableProperty]
        private string _selectedReportType = "Sales Summary";

        [ObservableProperty]
        private decimal _totalSales;

        [ObservableProperty]
        private int _totalTransactions;

        [ObservableProperty]
        private decimal _averageSale;

        [ObservableProperty]
        private double _profitMargin;

        [ObservableProperty]
        private ObservableCollection<ReportItem> _reportData = new();

        public ReportsViewModel()
        {
            _context = DatabaseService.Context;
            Title = "Reports & Analytics";
            _ = LoadReportDataAsync();
        }

        [RelayCommand]
        private async Task GenerateReportAsync()
        {
            await ExecuteWithLoadingAsync(async () =>
            {
                await LoadReportDataAsync();
                SetStatus("Report generated successfully");
            }, "Generating report...");
        }

        [RelayCommand]
        private async Task ExportToCsvAsync()
        {
            try
            {
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = $"SMARTPOS_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    await ExecuteWithLoadingAsync(async () =>
                    {
                        var csv = GenerateCsvReport();
                        await File.WriteAllTextAsync(saveFileDialog.FileName, csv);
                        SetStatus($"Report exported to {saveFileDialog.FileName}");
                    }, "Exporting report...");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error exporting report: {ex.Message}", true);
            }
        }

        private async Task LoadReportDataAsync()
        {
            var query = _context.Sales
                .Where(s => s.SaleDate >= StartDate && s.SaleDate <= EndDate)
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product);

            var sales = await query.ToListAsync();

            // Calculate summary statistics
            TotalSales = sales.Sum(s => s.Total);
            TotalTransactions = sales.Count;
            AverageSale = TotalTransactions > 0 ? TotalSales / TotalTransactions : 0;

            // Calculate profit
            var totalCost = sales.SelectMany(s => s.SaleItems)
                .Sum(si => si.Quantity * si.Product.BuyingPrice);
            var profit = TotalSales - totalCost;
            ProfitMargin = TotalSales > 0 ? (double)(profit / TotalSales) : 0;

            // Generate report data based on selected type
            ReportData.Clear();

            switch (SelectedReportType)
            {
                case "Sales Summary":
                    GenerateSalesSummary(sales);
                    break;
                case "Product Sales":
                    GenerateProductSales(sales);
                    break;
                case "Category Sales":
                    GenerateCategorySales(sales);
                    break;
                case "Profit Analysis":
                    GenerateProfitAnalysis(sales);
                    break;
            }
        }

        private void GenerateSalesSummary(List<Sale> sales)
        {
            var salesByDate = sales
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new ReportItem
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    ProductName = "Daily Summary",
                    Category = "-",
                    Quantity = g.Count(),
                    UnitPrice = g.Average(s => s.Total),
                    Total = g.Sum(s => s.Total),
                    Profit = g.Sum(s => s.Total) - 
                            g.SelectMany(s => s.SaleItems)
                             .Sum(si => si.Quantity * si.Product.BuyingPrice)
                })
                .OrderByDescending(x => x.Date)
                .ToList();

            foreach (var item in salesByDate)
                ReportData.Add(item);
        }

        private void GenerateProductSales(List<Sale> sales)
        {
            var productSales = sales
                .SelectMany(s => s.SaleItems)
                .GroupBy(si => si.Product.Name)
                .Select(g => new ReportItem
                {
                    Date = "-",
                    ProductName = g.Key,
                    Category = g.First().Product.Category,
                    Quantity = g.Sum(si => si.Quantity),
                    UnitPrice = g.Average(si => si.UnitPrice),
                    Total = g.Sum(si => si.TotalPrice),
                    Profit = g.Sum(si => (si.UnitPrice - si.Product.BuyingPrice) * si.Quantity)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            foreach (var item in productSales)
                ReportData.Add(item);
        }

        private void GenerateCategorySales(List<Sale> sales)
        {
            var categorySales = sales
                .SelectMany(s => s.SaleItems)
                .GroupBy(si => si.Product.Category)
                .Select(g => new ReportItem
                {
                    Date = "-",
                    ProductName = "Category Summary",
                    Category = g.Key,
                    Quantity = g.Sum(si => si.Quantity),
                    UnitPrice = g.Average(si => si.UnitPrice),
                    Total = g.Sum(si => si.TotalPrice),
                    Profit = g.Sum(si => (si.UnitPrice - si.Product.BuyingPrice) * si.Quantity)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            foreach (var item in categorySales)
                ReportData.Add(item);
        }

        private void GenerateProfitAnalysis(List<Sale> sales)
        {
            var profitAnalysis = sales
                .SelectMany(s => s.SaleItems)
                .Select(si => new ReportItem
                {
                    Date = si.Sale.SaleDate.ToString("yyyy-MM-dd"),
                    ProductName = si.Product.Name,
                    Category = si.Product.Category,
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice,
                    Total = si.TotalPrice,
                    Profit = (si.UnitPrice - si.Product.BuyingPrice) * si.Quantity,
                    ProfitMargin = si.UnitPrice > 0 ? 
                        (double)((si.UnitPrice - si.Product.BuyingPrice) / si.UnitPrice) : 0
                })
                .OrderByDescending(x => x.Profit)
                .ToList();

            foreach (var item in profitAnalysis)
                ReportData.Add(item);
        }

        private string GenerateCsvReport()
        {
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Date,Product,Category,Quantity,Unit Price,Total,Profit");

            foreach (var item in ReportData)
            {
                csv.AppendLine($"{item.Date},{item.ProductName},{item.Category},{item.Quantity}," +
                             $"{item.UnitPrice},{item.Total},{item.Profit}");
            }

            return csv.ToString();
        }

        partial void OnSelectedReportTypeChanged(string value)
        {
            _ = Task.Run(LoadReportDataAsync);
        }

        partial void OnStartDateChanged(DateTime value)
        {
            _ = Task.Run(LoadReportDataAsync);
        }

        partial void OnEndDateChanged(DateTime value)
        {
            _ = Task.Run(LoadReportDataAsync);
        }
    }

    public class ReportItem
    {
        public string Date { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public decimal Profit { get; set; }
        public double ProfitMargin { get; set; }
    }
}
