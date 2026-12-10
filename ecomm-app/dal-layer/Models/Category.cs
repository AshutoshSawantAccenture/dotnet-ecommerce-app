using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public Guid? ParentCategoryId { get; set; }

        public Category ParentCategory { get; set; } = new Category();

        public ICollection<Category>? SubCategories { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
