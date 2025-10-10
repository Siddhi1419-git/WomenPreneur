using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WomenPreneur.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        public string OrderNumber { get; set; } = string.Empty;
        
        public DateTime OrderDate { get; set; } = DateTime.Now;
        
        [Required]
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Shipped, Delivered, Cancelled
        
        [Required]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Required]
        public string CustomerPhone { get; set; } = string.Empty;
        
        [Required]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [Required]
        public string City { get; set; } = string.Empty;
        
        [Required]
        public string State { get; set; } = string.Empty;
        
        [Required]
        public string ZipCode { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }
        
        [Required(ErrorMessage = "Payment method is required.")]
        [RegularExpression("^Cash on Delivery$", ErrorMessage = "Currently only Cash on Delivery is available.")]
        public string? PaymentMethod { get; set; }
        
        public string? PaymentStatus { get; set; } = "Pending";
        
        public string? TransactionId { get; set; }
        
        public string? Notes { get; set; }
        
        // Foreign key to the buyer
        public int? BuyerId { get; set; }
        public User? Buyer { get; set; }
        
        // Navigation property to order items
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
