using AutoMapper;
using Ecommerce.Domin.Contracts;
using Ecommerce.Domin.Entities;
using Ecommrce.App.Common;
using Ecommrce.App.Contracts;
using Ecommrce.App.DTOs.BasketDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository , IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan TLV = default, CancellationToken ct = default)
        {
            var CustomerBasket = _mapper.Map<CustomerBasket>(basket);

            var basketResult = await _basketRepository.CreatOrUpdateBasketAsync(CustomerBasket, TLV, ct);

            return basketResult == null ? Result<BasketDto>.Fail(Error.Failure("Failed to create or update basket"))
                : Result<BasketDto>.Ok(basket);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            var result = await _basketRepository.DeleteBasketAsync(basketId, ct);
            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("Failed to delete basket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId, ct);
            return basket == null ? Result<BasketDto>.Fail(Error.Failure("Basket not found")) : Result<BasketDto>.Ok(_mapper.Map<BasketDto>(basket));
        }

        }
    }
