using Ecommerce.Domin.Contracts;
using Ecommrce.App.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Ecommrce.App.Services
{
    public class CacheService : ICacheService
    {
        private readonly ICacheRepository _cacheRepo;
        public CacheService(ICacheRepository cacheRepo)
        {
            _cacheRepo = cacheRepo;
        }

        public async Task<string?> GetDataAsync(string cacheKey, CancellationToken ct = default)
        {
            return await _cacheRepo.GetAsync(cacheKey, ct);
        }


        public async Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        {
            var jsonValue = JsonSerializer.Serialize(cacheValue , new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            await _cacheRepo.SetAsync(cacheKey, jsonValue, TimeToLive, ct);
        }
    }
}
