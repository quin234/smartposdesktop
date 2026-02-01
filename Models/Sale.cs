using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace SMARTPOS.Models
{
    public class Sale
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public DateTime SaleDate { get; set; } = DateTime.Now;
        
        [Required]
        public decimal Subtotal { get; set; }
        
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        
        [Required]
        public decimal Total { get; set; }
        
        [Required]
        public PaymentMethod PaymentMethod { get; set; }
        
        [Required]
        public int CashierId { get; set; }
        public User? Cashier { get; set; }
        
        public string ReceiptNumber { get; set; } = string.Empty;
        
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        
        public bool IsCompleted { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation property for sale items
        public virtual List<SaleItem> SaleItems { get; set; } = new();
    }
    
    public class SaleItem
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int SaleId { get; set; }
        public Sale? Sale { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        
        [Required]
        public string ProductName { get; set; } = string.Empty;
        
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        public decimal UnitPrice { get; set; }
        
        [Required]
        public decimal TotalPrice { get; set; }
    }
    
    public enum PaymentMethod
    {
        Cash = 1,
        Card = 2,
        MobileMoney = 3
    }
}
