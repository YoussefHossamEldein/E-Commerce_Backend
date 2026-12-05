using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IOrderService
    {
        Task<Result<OrderDto>> CreateOrderAsync(CreateOrderDto createOrderDto, string email, CancellationToken ct = default);

        Task<Result<IReadOnlyList<OrderDto>>> GetAllOrdersForUserAsync(string email, CancellationToken ct = default);
        Task<Result<OrderDto>> GetOrderByIdAndEmailForUserAsync(string email, Guid orderId, CancellationToken ct = default);
        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(CancellationToken ct = default);
    }
}
