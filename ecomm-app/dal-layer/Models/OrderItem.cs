using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }

        public Guid ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public Order Order { get; set; } = new Order();

        public Product Product { get; set; } = new Product();

    }
}
