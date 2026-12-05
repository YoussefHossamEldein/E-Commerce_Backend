using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using E_Commerce.Infrastructure.Identity.Services;
using E_Commerce.Infrastructure.Payments;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection service,
            IConfiguration configuration)
        {

            service.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            service.AddSingleton<IConnectionMultiplexer>(config =>
            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection"));
            });
            service.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
            });
            service.AddSingleton<ICacheRepository, CacheRepository>();
            service.AddScoped<IBasketRepository, BasketRepository>();
            service.AddScoped<IUnitOfWork, UnitOfWork>();
            service.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
            service.AddKeyedScoped<IDataSeeder, IdentityDataSeeder>("Identity");
            service.AddSingleton<IStripeClient>(_ => new StripeClient(configuration["Stripe:SecretKey"]));
            service.AddScoped<IIdentityService, E_Commerce.Infrastructure.Identity.Services.IdentityService>();
            service.AddScoped<ITokenService, E_Commerce.Infrastructure.Identity.Services.TokenService>();
          
            service.AddScoped<PaymentIntentService>();
            service.AddScoped<IPaymentGateway, StripePaymentGateway>();
            service.AddIdentityCore<ApplicationUser>()
             .AddRoles<IdentityRole>()
             .AddEntityFrameworkStores<StoreIdentityDbContext>();

            return service;
        }
    }
}
