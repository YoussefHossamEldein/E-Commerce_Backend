using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto orderDto, CancellationToken ct = default)
        {
            return ToActionResult(await _orderService.CreateOrderAsync(orderDto, GetEmailFromToken(), ct));
        }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAllOrders(CancellationToken ct = default)
        {
            var orders = await _orderService.GetAllOrdersForUserAsync(GetEmailFromToken(), ct);
            return ToActionResult(orders);
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderDto>> GetOrderByIdAsync(Guid orderId, CancellationToken ct = default)
        {
            return ToActionResult(await _orderService.GetOrderByIdAndEmailForUserAsync(GetEmailFromToken(), orderId, ct));
        }
        [HttpGet("delivery-methods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveyMethods(CancellationToken ct = default)
        {
            return ToActionResult(await _orderService.GetDeliveryMethodsAsync(ct));
        }
    
    }
}
