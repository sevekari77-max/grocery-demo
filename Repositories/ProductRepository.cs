using GroceryApi.Data;
using GroceryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryApi.Repositories;

public class ProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Product>> GetAllAsync()
    {
        return _context.Products.ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return _context.Products.FirstOrDefaultAsync(p => p.Id == id);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }
}
