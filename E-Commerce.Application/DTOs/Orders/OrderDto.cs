using E_Commerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.DTOs.Orders
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; }
        public AddressDto ShippingAddress{ get; set; }
        public string DeliveryMethod { get; set; } = default!;
        public decimal DeliveryMethodCost { get; set; }
        public string Status { get; set; } = default!;
        public decimal SubTotal  { get; set; }
        public decimal Total { get; set; }

        public IReadOnlyList<OrderItemDto> Items { get; set; }
    }
}
