using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WomenPreneur.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        
        public int Quantity { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }
        
        // Foreign key to the order
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        
        // Foreign key to the product
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        
        // Foreign key to the entrepreneur who owns the product
        public int? EntrepreneurId { get; set; }
        public User? Entrepreneur { get; set; }
    }
}
