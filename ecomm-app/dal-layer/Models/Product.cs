using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public Guid CategoryId { get; set; }

        public Category Category { get; set; }  = new Category();

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    }
}
