using MediatR;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.DTOs;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Interfaces;
using StockMaster.Application.Features.Products.Handlers;
using StockMaster.Application.Features.Products.Commands;

namespace StockMaster.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;

    public ProductsController(IProductRepository productRepository, IMapper mapper, IMediator mediator)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        // Mapeamos la lista de Entidades a una lista de DTOs
        return Ok(_mapper.Map<IEnumerable<ProductReadDto>>(products));
    }

    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> Create(ProductCreateDto dto)
    {
        // El controlador ya no sabe NADA de repositorios ni de lógica
        // Solo envía el comando al mediador
        var result = await _mediator.Send(new CreateProductCommand(dto));
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        
        if (product == null)
        {
            return NotFound(new { message = $"Producto con ID {id} no encontrado." });
        }

        await _productRepository.DeleteAsync(id);
        return NoContent(); // 204: Operación exitosa, pero no hay contenido que devolver
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductUpdateDto updateDto)
    {
        var productEntity = await _productRepository.GetByIdAsync(id);

        if (productEntity == null)
            return NotFound();

        // Mapeamos los cambios del DTO a la entidad que ya existe
        _mapper.Map(updateDto, productEntity);

        await _productRepository.UpdateAsync(productEntity);
        return NoContent();
    }
}