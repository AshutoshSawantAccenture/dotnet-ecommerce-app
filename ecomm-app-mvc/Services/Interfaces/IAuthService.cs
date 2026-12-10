using ecomm_app.dal_layer.models;
using ecomm_app_mvc.Models;

namespace ecomm_app_mvc.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterUserAsync(RegisterUserViewModel user);
        Task<LoginResultModel> LoginUserAsync(LoginUserViewModel user);
        Task<User?> GetUserDetails(string email);
    }
}
