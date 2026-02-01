using SMARTPOS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace SMARTPOS.Services
{
    public class ReceiptService
    {
        public static string GenerateReceipt(Sale sale, List<SaleItem> saleItems, string shopName = "SMART POS")
        {
            var receipt = new StringBuilder();

            // Header
            receipt.AppendLine(shopName);
            receipt.AppendLine(new string('=', shopName.Length));
            receipt.AppendLine($"Date: {sale.SaleDate:yyyy-MM-dd HH:mm:ss}");
            receipt.AppendLine($"Cashier: {sale.Cashier?.FullName ?? "Unknown"}");
            receipt.AppendLine($"Receipt #: {sale.Id:D6}");
            receipt.AppendLine();

            // Items
            receipt.AppendLine("ITEMS");
            receipt.AppendLine(new string('-', 40));
            receipt.AppendLine($"{"Item",-20} {"Qty",5} {"Price",8} {"Total",8}");
            receipt.AppendLine(new string('-', 40));

            foreach (var item in saleItems)
            {
                var itemName = item.Product?.Name ?? "Unknown";
                if (itemName.Length > 20)
                    itemName = itemName.Substring(0, 17) + "...";

                receipt.AppendLine($"{itemName,-20} {item.Quantity,5} {item.UnitPrice,8:C} {item.TotalPrice,8:C}");
            }

            receipt.AppendLine(new string('-', 40));

            // Totals
            receipt.AppendLine($"Subtotal: {sale.Subtotal,28:C}");
            
            if (sale.Discount > 0)
                receipt.AppendLine($"Discount: {sale.Discount,28:C}");
            
            if (sale.Tax > 0)
                receipt.AppendLine($"Tax: {sale.Tax,28:C}");

            receipt.AppendLine($"TOTAL: {sale.Total,28:C}");
            receipt.AppendLine();

            // Payment
            receipt.AppendLine($"Payment Method: {sale.PaymentMethod}");
            // Note: CashReceived and ChangeAmount would need to be added to Sale model for cash payments

            receipt.AppendLine();
            receipt.AppendLine("Thank you for shopping with us!");
            receipt.AppendLine("Please come again!");

            return receipt.ToString();
        }

        public static string GenerateReceiptPreview(Sale sale, List<SaleItem> saleItems, string shopName = "SMART POS")
        {
            return GenerateReceipt(sale, saleItems, shopName);
        }

        public static async Task<bool> PrintReceiptAsync(Sale sale, List<SaleItem> saleItems, string shopName = "SMART POS")
        {
            try
            {
                var receipt = GenerateReceipt(sale, saleItems, shopName);
                
                // For now, just save to a file as a placeholder
                // In a real implementation, you would use ESC/POS commands to print to thermal printer
                var receiptsFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "SMARTPOS",
                    "Receipts");

                Directory.CreateDirectory(receiptsFolder);

                var receiptFile = Path.Combine(
                    receiptsFolder,
                    $"Receipt_{sale.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

                await File.WriteAllTextAsync(receiptFile, receipt);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
