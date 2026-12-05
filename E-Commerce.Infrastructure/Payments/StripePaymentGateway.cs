using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Payments
{
    public class StripePaymentGateway : IPaymentGateway
    {
        private readonly PaymentGatewaySettings _payment;
        private readonly PaymentIntentService _paymentIntentService;
        public StripePaymentGateway(IOptions<PaymentGatewaySettings> options,
            PaymentIntentService paymentIntentService)
        {
            _payment = options.Value;
            _paymentIntentService = paymentIntentService;
        }
        public async Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount,string currency, CancellationToken ct = default)
        {
            var options = new PaymentIntentCreateOptions()
            {
                Amount = (long)amount,
                Currency = currency,
                AllowedPaymentMethodTypes = ["card"]
            };
            var intent = await _paymentIntentService.CreateAsync(options);
            return new PaymentIntentResult(intent.Id, intent.ClientSecret);
        }

        public async Task<PaymentIntentResult> UpdatePaymentIntentAsync(string paymentIntentId, decimal amount, CancellationToken ct = default)
        {
            var options = new PaymentIntentUpdateOptions()
            {
                Amount = (long)amount
            };
            var intent = await _paymentIntentService.UpdateAsync(paymentIntentId,options);
            return new PaymentIntentResult(intent.Id, intent.ClientSecret);
        }
    }
}
