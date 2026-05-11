using Microsoft.EntityFrameworkCore;
using MVC.Models;

namespace MVC
{
    public class AppDbContext : DbContext
    {
        
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Restaurant> Restaurants { get; set; }

        public DbSet<Variant> Variants { get; set; }

        public DbSet<Category> Categories{ get; set; }

        public DbSet<Product> Products { get; set; }
        
        public DbSet<Order> Orders { get; set; }
    }
}