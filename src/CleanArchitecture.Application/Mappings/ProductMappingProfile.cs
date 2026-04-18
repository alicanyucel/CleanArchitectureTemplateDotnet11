using AutoMapper;
using CleanArchitecture.Application.Features.Products.Dtos;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Mappings;

public sealed class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}
