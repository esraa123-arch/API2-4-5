using System;
using System.Collections.Generic;
using System.Text;
using Ecommerce.Domin.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Data
{
    public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
    {
       public DbSet<Product> Products { get; set; }

       public DbSet<ProductBrand> ProductBrands { get; set; }
       public DbSet<ProductType> productTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);
        }
    }
}
