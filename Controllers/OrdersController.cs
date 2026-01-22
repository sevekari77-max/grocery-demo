using GroceryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GroceryApi.Controllers;

public record OrderRequest(int ProductId, int Quantity);

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;

    public OrdersController(OrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Post(OrderRequest request)
    {
        await _service.PlaceOrderAsync(request.ProductId, request.Quantity);
        return Ok(new { message = "Order placed successfully" });
    }
}
