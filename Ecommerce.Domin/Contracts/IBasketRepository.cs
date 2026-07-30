using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Domin.Entities;

namespace Ecommerce.Domin.Contracts
{
    public interface IBasketRepository
    {
        Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default);
        Task<CustomerBasket?> CreatOrUpdateBasketAsync(CustomerBasket basket , TimeSpan? TimeToLive = default , CancellationToken ct = default);
        Task<bool> DeleteBasketAsync(string basketId , CancellationToken ct = default);
    }
}
