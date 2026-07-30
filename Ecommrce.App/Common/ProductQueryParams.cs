using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.Common
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? Search { get; set; }
        public ProductSortOptions Sort { get; set; }
        public int PageIndex { get; set; }
        private const int MaxPageSize = 10;
        private const int DefaultPageSize = 5;

        private int pageSize;

        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? DefaultPageSize : value);
        }
    }
}
