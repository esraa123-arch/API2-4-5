using AutoMapper;
using Ecommerce.Domin.Entities;
using Ecommrce.App.DTOs.BasketDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.Profiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile() 
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItems, BasketItemDto>().ReverseMap();
        }
    }
}
