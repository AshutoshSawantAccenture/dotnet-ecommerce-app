using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using ecomm_app.dal_layer.models.enums;

namespace ecomm_app.dal_layer.models
{
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; } // Pending, Paid, Shipped, Delivered...

        public Guid ShippingAddressId { get; set; }

        public Address ShippingAddress { get; set; } = new Address();

        public ICollection<OrderItem> Items { get; set; }  = new List<OrderItem>();

        public Payment Payment { get; set; } = new Payment();

    }
}
