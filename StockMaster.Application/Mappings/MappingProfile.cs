using AutoMapper;
using StockMaster.Application.DTOs;
using StockMaster.Domain.Entities;

namespace StockMaster.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // De Entidad a DTO (Lectura)
        CreateMap<Product, ProductReadDto>();

        // De DTO a Entidad (Escritura)
        CreateMap<ProductCreateDto, Product>();
        
        CreateMap<ProductUpdateDto, Product>();
    }
}