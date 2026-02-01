namespace SMARTPOS.Models
{
    public class CartItem
    {
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
        
        public CartItem(Product product, int quantity = 1)
        {
            Product = product;
            Quantity = quantity;
            UnitPrice = product.SellingPrice;
        }
    }
}
