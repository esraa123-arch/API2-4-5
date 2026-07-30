using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domin.Contracts
{
    public interface IDataSeeder
    {
        Task SeedDataAsync(CancellationToken ct = default);
    }
}
