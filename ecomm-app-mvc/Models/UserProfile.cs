using ecomm_app.dal_layer.models.enums;

namespace ecomm_app_mvc.Models
{
    public class UserProfile
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public UserRole Role { get; set; } = UserRole.Customer;
    }
}
