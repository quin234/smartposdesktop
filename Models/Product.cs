using System.ComponentModel.DataAnnotations;
using System;

namespace SMARTPOS.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string Barcode { get; set; } = string.Empty;
        
        [Required]
        public string Category { get; set; } = string.Empty;
        
        [Required]
        public decimal BuyingPrice { get; set; }
        
        [Required]
        public decimal SellingPrice { get; set; }
        
        [Required]
        public int StockQuantity { get; set; }
        
        public int LowStockThreshold { get; set; } = 10;
        
        public string Description { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
