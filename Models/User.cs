using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WomenPreneur.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)] // Corrected: Using StringLength for consistency and validation
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty; // Corrected: Renamed for security best practices

        [Required]
        public string Role { get; set; } = string.Empty; // "Entrepreneur" or "Buyer"

        public string? ProfilePicturePath { get; set; } // Path to profile picture
        
        [StringLength(100)]
        public string? ProfessionalTitle { get; set; } // e.g., "CEO", "Founder", "Business Owner"

        // Navigation properties for one-to-many relationships
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Story> Stories { get; set; } = new List<Story>();
    }
}