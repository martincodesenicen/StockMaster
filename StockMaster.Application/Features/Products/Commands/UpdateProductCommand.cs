using MediatR;
using StockMaster.Application.DTOs;

namespace StockMaster.Application.Features.Products.Commands;

public record UpdateProductCommand(int Id, ProductUpdateDto UpdateDto) : IRequest<bool>;