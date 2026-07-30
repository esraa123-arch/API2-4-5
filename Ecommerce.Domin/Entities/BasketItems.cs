using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domin.Entities
{
    public class BasketItems
    {
        public int ID { get; set; }
        public string ProductName { get; set; } = default!;
        public string ProductUrl { get; set; } = default!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }


    }
}
