using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all products
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetAllProducts()
    {
        // TODO: Implement GetProductsQuery
        return Ok("Products endpoint - To be implemented");
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult> GetProduct(int id)
    {
        // TODO: Implement GetProductByIdQuery
        return Ok($"Product {id} - To be implemented");
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    [HttpPost]
    public async Task<ActionResult> CreateProduct([FromBody] object createProductDto)
    {
        // TODO: Implement CreateProductCommand
        return Ok("Create product - To be implemented");
    }
}

