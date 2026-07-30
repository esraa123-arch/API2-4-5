using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Ecommrce.App.DTOs.BasketDtos;
using Ecommrce.App.Common;

namespace Ecommrce.App.Contracts
{
    public interface IBasketService
    {
        // Get Basket
        Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default);

        // Create or Update Basket

        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan TLV = default, CancellationToken ct = default);

        // Delete Basket
        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);
    }
}
