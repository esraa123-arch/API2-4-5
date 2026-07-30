using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.DTOs.BasketDtos
{
    public class BasketDto
    {
        public string Id { get; set; }
        public ICollection<BasketItemDto> Items { get; set; } 
    }
}
