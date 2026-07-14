using AutoMapper;
using ProductsAPI.Application.DTOs;
using ProductsAPI.Domain.Entities;

namespace ProductsAPI.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ConstructUsing((src, ctx) => new ProductDto(
                src.Id,
                src.ProductName,
                src.CreatedBy,
                src.CreatedOn,
                src.ModifiedBy,
                src.ModifiedOn,
                ctx.Mapper.Map<IEnumerable<ItemDto>>(src.Items)
            ));

        CreateMap<Item, ItemDto>()
            .ConstructUsing(src => new ItemDto(src.Id, src.ProductId, src.Quantity));

        CreateMap<CreateProductDto, Product>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.ProductName))
            .ForMember(d => d.CreatedOn, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<CreateItemDto, Item>()
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductId))
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity));
    }
}
