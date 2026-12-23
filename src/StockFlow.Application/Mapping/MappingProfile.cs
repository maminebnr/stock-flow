using StockFlow.Application.Dtos;
using StockFlow.Domain.Entities;
using AutoMapper;
namespace StockFlow.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductReadDto>();
        CreateMap<Product, ProductDetailsDto>()
        .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name));
        CreateMap<ProductCreateDto, Product>();
        CreateMap<User, UserDto>();
    }

}

