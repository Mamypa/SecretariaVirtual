using AutoMapper;
using MeuProjeto.Application.DTOs.Products;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Mapping;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>();
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
    }
}
