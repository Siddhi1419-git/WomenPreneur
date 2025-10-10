using System;
using System.ComponentModel.DataAnnotations;

namespace WomenPreneur.Models
{
    public class Story
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime PublishedOn { get; set; } = DateTime.Now;

        // Foreign Key to Entrepreneur
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
