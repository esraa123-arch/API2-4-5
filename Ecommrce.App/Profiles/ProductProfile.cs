using AutoMapper;
using Ecommerce.Domin.Entities.Products;
using Ecommrce.App.DTOs.ProductDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.productBrand.Name))
                .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.productType.Name));
        }
    }
}
