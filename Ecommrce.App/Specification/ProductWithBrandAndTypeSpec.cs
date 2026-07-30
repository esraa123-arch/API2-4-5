using Ecommerce.Domin.Entities.Products;
using Ecommrce.App.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Ecommrce.App.Specification
{
    public class ProductWithBrandAndTypeSpec : BaseSpecification<Product, int>
    {
        // Get all products with their brands and types
        public ProductWithBrandAndTypeSpec(ProductQueryParams queryParams) : base
            (P => (!queryParams.BrandId.HasValue || P.BrandId == queryParams.BrandId.Value) && (queryParams.TypeId.HasValue || P.TypeId == queryParams.TypeId.Value)
            && (string.IsNullOrWhiteSpace(queryParams.Search) || P.Name.ToLower().Contains(queryParams.Search.ToLower())))
            
        {
            AddInclude(p => p.productBrand);
            AddInclude(p => p.productType);
            switch (queryParams.Sort)
            {
                case ProductSortOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;
                case ProductSortOptions.NameDesc: AddOrderByDescending(P => P.Name);
                    break;
                case ProductSortOptions.PriceAsc: AddOrderBy(P => P.Price);
                    break;
                case ProductSortOptions.PriceDesc:
                    AddOrderByDescending(P => P.Price);
                    break;
                default:
                    AddOrderBy(P => P.Id);
                    break;
            }
            // Pagination
            ApplyPagination(queryParams.PageSize , queryParams.PageIndex);
        }
        // Get a specific product by id with its brand and type
        public ProductWithBrandAndTypeSpec(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.productBrand);
            AddInclude(p => p.productType);
        }
    }
}