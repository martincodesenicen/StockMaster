using Microsoft.AspNetCore.Mvc;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Interfaces;

namespace StockMaster.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    // El sistema nos entrega automáticamente el repositorio que registramos en Program.cs
    public ProductsController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        return Ok(products);
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> Create(Product product)
    {
        // Por ahora usamos la entidad directamente (luego usaremos DTOs)
        await _productRepository.AddAsync(product);
        return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
    }
}