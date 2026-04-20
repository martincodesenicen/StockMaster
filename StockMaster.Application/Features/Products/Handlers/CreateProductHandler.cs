using AutoMapper;
using MediatR;
using StockMaster.Application.Features.Products.Commands;
using StockMaster.Application.DTOs;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Interfaces;

namespace StockMaster.Application.Features.Products.Handlers;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductReadDto>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public CreateProductHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductReadDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Product>(request.ProductDto);
        await _repository.AddAsync(entity);
        return _mapper.Map<ProductReadDto>(entity);
    }
}