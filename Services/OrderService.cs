using GroceryApi.Data;
using GroceryApi.Models;
using GroceryApi.Repositories;
using GroceryApi.Exceptions;

namespace GroceryApi.Services;

public class OrderService
{
    private readonly AppDbContext _context;
    private readonly ProductRepository _productRepo;
    private readonly OrderRepository _orderRepo;

    public OrderService(
        AppDbContext context,
        ProductRepository productRepo,
        OrderRepository orderRepo)
    {
        _context = context;
        _productRepo = productRepo;
        _orderRepo = orderRepo;
    }

    public async Task PlaceOrderAsync(int productId, int quantity)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var product = await _productRepo.GetByIdAsync(productId);

        if (product == null)
            throw new NotFoundException("Product not found");

        if (product.Stock < quantity)
            throw new BadRequestException("Insufficient stock");

        product.Stock -= quantity;

        var order = new Order
        {
            ProductId = productId,
            Quantity = quantity,
            TotalPrice = product.Price * quantity,
            CreatedAt = DateTime.UtcNow
        };

        _productRepo.Update(product);
        await _orderRepo.AddAsync(order);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}

