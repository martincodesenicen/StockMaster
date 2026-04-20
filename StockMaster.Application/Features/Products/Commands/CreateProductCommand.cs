using MediatR;
using StockMaster.Application.DTOs;

namespace StockMaster.Application.Features.Products.Commands;

// IRequest<ProductReadDto> significa: "Este comando devuelve un ProductReadDto"
public record CreateProductCommand(ProductCreateDto ProductDto) : IRequest<ProductReadDto>;