using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WomenPreneur.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public string? PhotoPath { get; set; }

        // Contact information for buyers
        [Required]
        public string ContactInfo { get; set; } = string.Empty;

        // Foreign key to link product to user (entrepreneur)
        public int? UserId { get; set; }
        
        // Navigation property to the user who created this product
        public User? User { get; set; }
    }
}
