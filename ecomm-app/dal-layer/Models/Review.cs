using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class Review : BaseEntity
    {
        public Guid ProductId { get; set; }

        public Guid UserId { get; set; }

        public int Rating { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Comment { get; set; }

        public int HelpfulCount { get; set; }

        public Product Product { get; set; } = new Product();

        public User User { get; set; } = new User();
    }
}
