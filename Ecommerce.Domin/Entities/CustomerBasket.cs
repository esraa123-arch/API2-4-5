using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domin.Entities
{
    public class CustomerBasket
    {
        public string id { get; set; }
        public ICollection<BasketItems> Items { get; set; } = [];
    }
}
