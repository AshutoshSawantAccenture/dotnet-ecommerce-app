using ecomm_app.dal_layer.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.interfaces
{
    public interface IProductRepository
    {
        Task<Product> GetByIdAsync(Guid id);
        Task<Product> GetByNameAsync(string name);
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}
