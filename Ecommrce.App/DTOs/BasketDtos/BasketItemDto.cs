using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ecommrce.App.DTOs.BasketDtos
{
    public class BasketItemDto
    {
        [Required(ErrorMessage = "Id is required")]
        public string Id { get; set; }
        [Required(ErrorMessage = "Product name is required")]
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;

        [Range(1,double.MaxValue)]
        public decimal Price { get; set; }

        [Range(1 , 50)]
        public int Quantity { get; set; }

    }
}
