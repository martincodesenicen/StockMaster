using AutoMapper;
using MediatR;
using StockMaster.Application.Features.Products.Commands;
using StockMaster.Application.DTOs;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Interfaces;
public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public DeleteProductHandler(IProductRepository repository) => _repository = repository;

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken ct)
    {
        var product = await _repository.GetByIdAsync(request.Id);
        if (product == null) return false;

        await _repository.DeleteAsync(request.Id);
        return true;
    }
}