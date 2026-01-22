using GroceryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Apple",
                Price = 1.5m,
                Stock = 10
            },
            new Product
            {
                Id = 2,
                Name = "Banana",
                Price = 1.0m,
                Stock = 5
            }
        );
    }
}
