using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IBasketRepository _basketRepository;
        public OrderService(IUnitOfWork unitOfWork,IMapper mapper,IBasketRepository basketRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _basketRepository = basketRepository;
        }
        public async Task<Result<OrderDto>> CreateOrderAsync(CreateOrderDto createOrderDto, string email, CancellationToken ct = default)
        {
            //1) Check if basket exists and contain items
            var basket = await _basketRepository.GetBasketAsync(createOrderDto.BasketId, ct);
            if (basket == null)
                return Result<OrderDto>.Fail(Error.NotFound($"Basket {createOrderDto.BasketId} is not found"));
            if (basket.Items.Count == 0)
                return Result<OrderDto>.Fail(Error.Validation("Basket is empty"));


            var exOrder = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(
                new PaymentIntentSpec(basket.PaymentIntentId));
            if(exOrder is not null)
            {
                _unitOfWork.GetRepository<Order, Guid>().Delete(exOrder);
            }
            
            
            //2) Get basket items 
            var items = new List<OrderItem>(basket.Items.Count);
            var productIds = basket.Items.Select(x => x.Id).ToHashSet();
            var products = (await _unitOfWork.GetRepository<Product, int>()
                            .GetAllAsync(new ProductWithIdSpecifications(productIds), ct)).ToDictionary(x=>x.Id);

            foreach(var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Result<OrderDto>.Fail(Error.Failure("Product not found"));
                items.Add(new OrderItem()
                {
                    Price = product.Price,

                    Quantity = item.Quantity,
                    Product = new ProductItemOrdered()
                    {
                        PictureUrl = product.PictureUrl,
                        ProductId = product.Id,
                        ProductName = product.Name
                    }

                });
            }

            //Get delivery method
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(createOrderDto.DeliveryMethodId);
            if (deliveryMethod == null)
                return Result<OrderDto>.Fail(Error.NotFound($"Delivery method {createOrderDto.DeliveryMethodId} is not found"));
            //Get shipping address
            var orderAddress =  _mapper.Map<AddressDto, OrderAddress>(createOrderDto.ShippingAddress);
            //Get SubTotal
            var subTotal = items.Sum(x => x.Quantity * x.Price);
            //Create order
            var order = new Order(email,deliveryMethod,orderAddress,items,subTotal,basket.PaymentIntentId);
             _unitOfWork.GetRepository<Order, Guid>().Add(order);
           var result =  await _unitOfWork.SaveChangesAsync(ct);
            if (result == 0)
                return Result<OrderDto>.Fail(Error.Failure("Failed to create order"));
            await _basketRepository.DeleteBasket(createOrderDto.BasketId,ct);
            return Result<OrderDto>.Ok(_mapper.Map<Order, OrderDto>(order));

        }

        public async Task<Result<IReadOnlyList<OrderDto>>> GetAllOrdersForUserAsync(string email, CancellationToken ct = default)
        {
            var spec = new OrderSpecifications(email);
            var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(spec, ct);
            if (orders.Any())
                return Result<IReadOnlyList<OrderDto>>.Ok(_mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderDto>>(orders));
            else
                return Result<IReadOnlyList<OrderDto>>.Fail(Error.NotFound($"No orders found for {email}"));
        }
        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(CancellationToken ct = default)
        {
            var deliverMethods = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetAllAsync(ct);
            if (deliverMethods.Any())
                return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(_mapper.Map<IReadOnlyList<DeliveryMethod>, IReadOnlyList<DeliveryMethodDto>>(deliverMethods));
            else
                return Result<IReadOnlyList<DeliveryMethodDto>>.Fail(Error.NotFound("Delivery methods are not found"));
        }

        public async Task<Result<OrderDto>> GetOrderByIdAndEmailForUserAsync(string email, Guid orderId, CancellationToken ct = default)
        {
            var spec = new OrderSpecifications(orderId, email);
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(spec, ct);
            if (order == null)
                return Result<OrderDto>.Fail(Error.NotFound($"Order {orderId} is not found"));
            else
                return Result<OrderDto>.Ok(_mapper.Map<Order, OrderDto>(order));

        }
    }
}
