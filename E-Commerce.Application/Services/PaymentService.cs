using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBasketRepository _basketRepository;
        private readonly IPaymentGateway _paymentGateway;
        private readonly IMapper _mapper;
        private readonly PaymentGatewaySettings _payment;
        public PaymentService(IUnitOfWork unitOfWork,IBasketRepository basketRepository,
            IPaymentGateway paymentGateway,
            IMapper mapper,
            IOptions<PaymentGatewaySettings> options )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _basketRepository = basketRepository;
            _payment = options.Value;
            _paymentGateway = paymentGateway;
        }
        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntent(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId, ct);
            if (basket == null)
                return Result<BasketDto>.Fail(Error.NotFound($"Basket {basketId} is not found"));
            if (!basket.Items.Any())
                return Result<BasketDto>.Fail(Error.Validation("Basket is empty"));
            if (!basket.DeliveryMethodId.HasValue)
                return Result<BasketDto>.Fail(Error.Validation("Delivery method is required"));
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value);
            if (deliveryMethod == null)
                return Result<BasketDto>.Fail(Error.NotFound($"Delivery method {basket.DeliveryMethodId}is not found"));
            basket.ShippingPrice = deliveryMethod.Cost;

            var productIds = basket.Items.Select(x => x.Id).ToHashSet();
            var products = (await _unitOfWork.GetRepository<Product, int>().GetAllAsync(
                new ProductWithIdSpecifications(productIds), ct)).ToDictionary(x => x.Id);

            foreach(var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Error.NotFound($"Product {product.Name} is not found");
                item.Price = product.Price;
            }
            var subTotal = basket.Items.Sum(x => x.Quantity * x.Price);
            var total = (long)(((subTotal + deliveryMethod.Cost) * 100m));
            if (string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var result = await _paymentGateway.CreatePaymentIntentAsync(total, _payment.DefaultCurrency, ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }
            else
            {
                await _paymentGateway.UpdatePaymentIntentAsync(basket.PaymentIntentId, total, ct);
            }
            await _basketRepository.CreateOrUpdateBasketAsync(basket, ct: ct);
            return Result<BasketDto>.Ok(_mapper.Map<CustomerBasket, BasketDto>(basket));

        }

        public async Task PaymentFailed(string paymentIntentId)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>()
                .GetByIdAsync(new PaymentIntentSpec(paymentIntentId));
            if (order == null)
                return;
            order.Status = OrderStatus.PaymentFailed;
           await _unitOfWork.SaveChangesAsync();
        }

        public async Task PaymentSucceeded(string paymentIntentId)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>()
               .GetByIdAsync(new PaymentIntentSpec(paymentIntentId));
            if (order == null)
                return;
            order.Status = OrderStatus.PaymentReceived;
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
