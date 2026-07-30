using Ecommerce.Domin.Contracts;
using Ecommerce.Domin.Entities;
using Ecommerce.Domin.Entities.Products;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Ecommerce.Infrastructure.Data.Data.DataSeeding
{
    public class CatalogDataSeed(StoreDbContext dbContext) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await dbContext.Database.MigrateAsync(ct);

                var rootPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                Console.WriteLine($"Seeding from: {rootPath}");

                var brandsAdded = await SeedDataIfEmptyAsync<ProductBrand, int>(rootPath, "brands.json", ct);
                var typesAdded = await SeedDataIfEmptyAsync<ProductType, int>(rootPath, "types.json", ct);

                // Persist brands/types before products so FK references resolve.
                if (brandsAdded || typesAdded)
                {
                    var lookupRows = await dbContext.SaveChangesAsync(ct);
                    Console.WriteLine($"Saved brands/types: {lookupRows} rows");
                }

                var productsAdded = await SeedDataIfEmptyAsync<Product, int>(rootPath, "products.json", ct);
                if (productsAdded)
                {
                    var productRows = await dbContext.SaveChangesAsync(ct);
                    Console.WriteLine($"Saved products: {productRows} rows");
                }

                if (brandsAdded || typesAdded || productsAdded)
                    Console.WriteLine("Data Seeded Successfully");
                else
                    Console.WriteLine("Seeding skipped: catalog data already present or seed files missing");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }

        private async Task<bool> SeedDataIfEmptyAsync<T, Tkey>(string rootPath, string fileName, CancellationToken ct)
            where T : BaseEntity<Tkey>
        {
            if (await dbContext.Set<T>().AnyAsync(ct))
            {
                Console.WriteLine($"Skip {fileName}: table already has data");
                return false;
            }

            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Skip {fileName}: file not found at {filePath}");
                return false;
            }

            await using var fileStream = File.OpenRead(filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, cancellationToken: ct);

            if (items is null || items.Count == 0)
            {
                Console.WriteLine($"Skip {fileName}: no items deserialized");
                return false;
            }

            dbContext.Set<T>().AddRange(items);
            Console.WriteLine($"Queued {items.Count} items from {fileName}");
            return true;
        }
    }
}
