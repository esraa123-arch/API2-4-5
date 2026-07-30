using Ecommerce.Domin.Contracts;

namespace WebApplicationApi1
{
    public static class WebAppicationExtentions
    {
        public static async Task<WebApplication> SeedAndMigrateDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var Seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");

            await Seeder.SeedDataAsync();
            return app;
        }
    }
}