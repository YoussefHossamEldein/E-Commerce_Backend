using E_Commerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        public Order(string buyerEmail , 
            DeliveryMethod deliveryMethod,
            OrderAddress shippingAddress,
            ICollection<OrderItem>items,
            decimal subTotal,
            string paymentIntentId)
        {

            BuyerEmail = buyerEmail;
            SubTotal = subTotal;
            Items = items;
            DeliveryMethod = deliveryMethod;
            ShippingAddress = shippingAddress;
            PaymentIntentId = paymentIntentId;
        }
        private Order()
        {
            
        }
        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public string PaymentIntentId { get; set; } = default!;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public OrderAddress ShippingAddress { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public int DeliveryMethodId { get; set; }
        public ICollection<OrderItem> Items { get; set; } = [];
        public decimal SubTotal { get; set; }
        public decimal GetTotal() => SubTotal + (DeliveryMethod?.Cost??0); 
    }
}
