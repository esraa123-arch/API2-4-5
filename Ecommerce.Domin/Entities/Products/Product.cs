using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domin.Entities.Products
{
    public class Product : BaseEntity<int>
    {

        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;

        public string PictureUrl { get; set; }

        public decimal Price { get; set; } 

        public ProductBrand productBrand { get; set; }

        public int BrandId { get; set; }

        public ProductType productType { get; set; }
        public int TypeId { get; set; }



    }
}
