using Microsoft.EntityFrameworkCore;
using WomenPreneur.Models;

namespace WomenPreneur.Data
{
    public class WomenPreneurDbContext : DbContext
    {
        public WomenPreneurDbContext(DbContextOptions<WomenPreneurDbContext> options)
            : base(options)
        {
        }

        // Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Story> Stories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
