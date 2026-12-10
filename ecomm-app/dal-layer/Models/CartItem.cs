using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class CartItem : BaseEntity
    {
        public Guid CartId { get; set; }

        public Guid ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public Cart Cart { get; set; } = new Cart();

        public Product Product { get; set; } = new Product();
    }
}
