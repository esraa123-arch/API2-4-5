using Ecommerce.Domin.Contracts;
using Ecommerce.Domin.Entities;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Ecommerce.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        // DbConnection -> Redis Database connection
        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection) 
        {
            _database = connection.GetDatabase();
        }
        public async Task<CustomerBasket?> CreatOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TimeToLive = null, CancellationToken ct = default)
        {
            var value = JsonSerializer.Serialize(basket);

            var result = await _database.StringSetAsync(basket.id, value, TimeToLive ?? TimeSpan.FromDays(7));
            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            return await _database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _database.StringGetAsync(basketId);

            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>((string)basket);
        }
    }
}
