using Ecommerce.Domin.Contracts;
using Ecommerce.Infrastructure.Data;
using Ecommerce.Infrastructure.DataSeeding;
using Ecommerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infrastructure
{
    public static class InfrastructureServiceRegister
    {
        public static IServiceCollection AddInfrastructureServices( this IServiceCollection service , IConfiguration configuration)
        {
            service.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            service.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
            });

            service.AddKeyedScoped<IDataSeeder, CatalogDataSeed>("Catalog"); 

            service.AddScoped<IUnitOfWork, UnitOfWork>();
            service.AddSingleton<IConnectionMultiplexer>(Config =>

            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
            });
            service.AddScoped<IBasketRepository, BasketRepository>();
            service.AddScoped<ICacheRepository,CacheRepository>();
            return service;
        }
    }
}
