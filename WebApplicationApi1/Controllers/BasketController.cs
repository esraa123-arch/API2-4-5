using Ecommrce.App.Common;
using Ecommrce.App.Contracts;
using Ecommrce.App.DTOs.BasketDtos;
using Microsoft.AspNetCore.Mvc;

namespace WebApplicationApi1.Controllers
{
    public class BasketController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }





        // GEt :: BaseUrl/api/basket/{Id}
        [HttpGet("{Id}")]
        public async Task<ActionResult<BasketDto>> GetBasket(string Id ,CancellationToken ct)
        {
            var result = await _basketService.GetBasketAsync(Id , ct);
            return ToActionResult(result);
        }

        // POST :: BaseUrl/api/basket  =>{Body}
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, CancellationToken ct)
        {
            var result = await _basketService.CreateOrUpdateBasketAsync(basket, ct:ct );
            return ToActionResult(result);
        }

        // DELETE :: BaseUrl/api/basket/{Id}
        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Id, CancellationToken ct)
        {
            var result = await _basketService.DeleteBasketAsync(Id, ct);
            return ToActionResult(result);
        }

    }
}
