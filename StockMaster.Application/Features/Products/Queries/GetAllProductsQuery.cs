using MediatR;
using StockMaster.Application.DTOs;

namespace StockMaster.Application.Features.Products.Queries;

// Esta query no necesita datos de entrada y devuelve una lista de DTOs
public record GetAllProductsQuery() : IRequest<IEnumerable<ProductReadDto>>;