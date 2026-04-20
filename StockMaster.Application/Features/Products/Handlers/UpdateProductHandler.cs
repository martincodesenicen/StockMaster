using AutoMapper;
using MediatR;
using StockMaster.Application.Features.Products.Commands;
using StockMaster.Domain.Interfaces;
public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public UpdateProductHandler(IProductRepository repo, IMapper mapper) 
    {
        _repository = repo;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await _repository.GetByIdAsync(request.Id);
        if (product == null) return false;

        _mapper.Map(request.UpdateDto, product);
        await _repository.UpdateAsync(product);
        return true;
    }
}