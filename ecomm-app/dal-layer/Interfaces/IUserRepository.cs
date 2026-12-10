using ecomm_app.dal_layer.models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ecomm_app.dal_layer.interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllAsync();
        Task<bool> AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}
