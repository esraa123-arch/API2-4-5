using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Identity.Entities
{
    public class Address
    {
        public int AddressId { get; set; }
        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public ApplicationUser User { get; set; }
        public string UserId { get; set; }  
    }
}
