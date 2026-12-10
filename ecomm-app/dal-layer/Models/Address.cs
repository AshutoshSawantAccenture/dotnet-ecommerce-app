using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class Address : BaseEntity
    {
        public Guid UserId { get; set; }

        public string? Street { get; set; }

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public int ZipCode { get; set; } 

        public bool IsDefault { get; set; }

        public User User { get; set; } = new User();

    }
}
