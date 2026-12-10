using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class Cart : BaseEntity
    {
        public Guid UserId { get; set; }

        public User User { get; set; } = new User();

        public ICollection<CartItem>? Items { get; set; }

    }
}
