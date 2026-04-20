using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.DTOs;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Interfaces;

namespace StockMaster.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductsController(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        // Mapeamos la lista de Entidades a una lista de DTOs
        return Ok(_mapper.Map<IEnumerable<ProductReadDto>>(products));
    }

    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> Create(ProductCreateDto productDto)
    {
        var product = _mapper.Map<Product>(productDto);
        await _productRepository.AddAsync(product);
        
        var readDto = _mapper.Map<ProductReadDto>(product);
        return CreatedAtAction(nameof(GetAll), new { id = readDto.Id }, readDto);
    }
}