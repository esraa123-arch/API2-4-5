using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
namespace Ecommrce.App.DTOs.ProductDtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public string ProductBrand { get; set; }
        public string ProductType { get; set; }
        decimal Price { get; set; }

            
    }
}
