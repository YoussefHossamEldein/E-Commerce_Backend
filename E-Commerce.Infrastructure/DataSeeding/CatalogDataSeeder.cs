using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.DataSeeding
{
    public class CatalogDataSeeder(StoreDbContext _dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                  await  _dbContext.Database.MigrateAsync(ct);
                var rootPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await SeedIfEmptyAsync<ProductBrand, int>(rootPath, "brands.json");
                await SeedIfEmptyAsync<ProductType, int>(rootPath, "types.json");
                await SeedIfEmptyAsync<DeliveryMethod, int>(rootPath, "deliveryMethods.json");
                await _dbContext.SaveChangesAsync();
                await SeedIfEmptyAsync<Product, int>(rootPath, "products.json");
                var result = await _dbContext.SaveChangesAsync(ct);
                if (result > 0)
                    logger.LogInformation("Data seeded successfully");
                else
                    logger.LogError("Failed to seed database");

            }catch(Exception ex)
            {
                logger.LogError(ex,"Failed to seed database");
               
            }
        }

        private  async Task SeedIfEmptyAsync<T,Key>(string rootPath, string fileName, CancellationToken ct = default) where T :BaseEntity<Key>
        {
            if(await _dbContext.Set<T>().AnyAsync())
            {
                logger.LogInformation("Table already has data");
                return;
            }
           var filePath= Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
                logger.LogError($"File {filePath} not found");

             using var fileStream = File.OpenRead(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };


            var data = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, options, ct);

            if (data?.Any() ?? false)
                _dbContext.AddRange(data);


                
        }
    }
}
