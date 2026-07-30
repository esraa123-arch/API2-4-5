using Ecommrce.App.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace WebApplicationApi1.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSeconds;
        public RedisCacheAttribute(int durationInSeconds = 60)
        {
            _durationInSeconds = durationInSeconds;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            // If data Exists in Cache => Get Data From Caching + Skip EndPoint

            // If Data Not Exists in Cache => Execute EndPoint + Storing Result in Cache [StatusCode.200k , Data]
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            var data = await cacheService.GetDataAsync(cacheKey);
            if (string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;

            }
            // URL : http://localhost:3000/api/Products
            // URL : http://localhost:3000/api/Products/ProductType=2
            // URL : http://localhost:3000/api/Products/ProductType=2&ProductBrand=3
            // URL : http://localhost:3000/api/Products/2


            // Get All Producs : BaseUrl/api/*
            // Get All Producs : BaseUrl/api/Products/ProductBrand=1&ProductType=2


            // cacheKey = http://localhost:3000/api/Products

            var executedContext = await next.Invoke();
            if (executedContext.Result is OkObjectResult { Value: not null } ok)
            {
                await cacheService.SetDataAsync(cacheKey , ok.Value , TimeSpan.FromSeconds(90));
            }
        }
        private static string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();

            key.Append(request.Path);

            // Specification [Sort , Pagination , Search , BrandId , TypeId ,...]
            if (request.Query.Any())
            {
                key.Append('?'); // BrandId , TypeId

                foreach (var (k, v) in request.Query.OrderBy(x => x.Key))
                {
                    // Key = BaseUrl/api/Product?BrandId=2&TypeId=1&
                    key.Append(k).Append('=').Append(v).Append('&');
                }
            }

            return key.ToString();
        }
    }
}
