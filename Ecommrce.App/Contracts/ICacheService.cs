using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDataAsync(string cacheKey , CancellationToken ct = default);
        Task SetDataAsync(string cacheKey , object cacheValue , TimeSpan? TimeToLive = default , CancellationToken ct = default);
    }
}
