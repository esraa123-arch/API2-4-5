using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domin.Contracts
{
    public interface ICacheRepository
    {
        // Get Cache
        Task<string?> GetAsync(string cacheKey , CancellationToken ct = default);

        // Set Cache
        Task SetAsync(string cacheKey , string cacheValue , TimeSpan? timeToLive = default  , CancellationToken ct = default);
    }
}
