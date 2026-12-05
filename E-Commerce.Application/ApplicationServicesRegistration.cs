using E_Commerce.Application.Contracts;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection service)
        {
            service.AddScoped<IProductService, ProductService>();
            service.AddAutoMapper(c => { }, typeof(ApplicationServicesRegistration).Assembly);
            service.AddScoped<IBasketService, BasketService>();
            service.AddSingleton<ICacheService, CacheService>();
            service.AddScoped<IOrderService, OrderService>();
            service.AddScoped<IAuthenticationService, AuthenticationService>();
            service.AddScoped<IPaymentService, PaymentService>();
            return service;
        }
    }
}
