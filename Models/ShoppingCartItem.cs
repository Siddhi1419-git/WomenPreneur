using WomenPreneur.Models;

namespace WomenPreneur.Models
{
    public class ShoppingCartItem
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        
        // Computed properties for easier access
        public decimal Price => Product?.Price ?? 0;
        public decimal TotalPrice => Price * Quantity;
        public string ProductName => Product?.Name ?? "Unknown Product";
    }
}
