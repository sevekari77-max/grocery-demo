using GroceryApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GroceryApi.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly ProductRepository _repo;

    public ProductsController(ProductRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var products = await _repo.GetAllAsync();
        return Ok(products);
    }
}
