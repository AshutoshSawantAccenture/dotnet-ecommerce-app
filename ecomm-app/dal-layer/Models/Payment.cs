using System;
using System.Collections.Generic;
using System.Text;
using ecomm_app.dal_layer.models.enums;

namespace ecomm_app.dal_layer.models
{
    public class Payment : BaseEntity
    {
        public Guid OrderId { get; set; }

        public decimal Amount { get; set; }

        public PaymentMethod PaymentMethod { get; set; } // Card, UPI, Paypal.

        public PaymentStatus Status { get; set; } // Success, Failed, Pending, Expired, Refund

        public string TransactionId { get; set; }   = string.Empty;

        public Order Order { get; set; } = new Order();

    }
}
