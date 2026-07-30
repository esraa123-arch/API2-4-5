using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domin.Entities
{
    public abstract class BaseEntity<Tkey>
    {
        public Tkey Id { get; set; }



    }
}
