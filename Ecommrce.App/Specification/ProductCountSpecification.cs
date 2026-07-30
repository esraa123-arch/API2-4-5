using Ecommerce.Domin.Entities.Products;
using Ecommrce.App.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.Specification
{
    public class ProductCountSpecification : BaseSpecification<Product , int>
    {
        public ProductCountSpecification(ProductQueryParams queryParams) : base
            (P => (!queryParams.BrandId.HasValue || P.BrandId == queryParams.BrandId.Value) && (queryParams.TypeId.HasValue || P.TypeId == queryParams.TypeId.Value)
            && (string.IsNullOrWhiteSpace(queryParams.Search) || P.Name.ToLower().Contains(queryParams.Search.ToLower())))

        {

        }
    }
}
