using MediatR;

namespace StockMaster.Application.Features.Products.Commands;

public record DeleteProductCommand(int Id) : IRequest<bool>;