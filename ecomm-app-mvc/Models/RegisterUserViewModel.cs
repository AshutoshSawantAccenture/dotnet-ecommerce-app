using System.ComponentModel.DataAnnotations;

namespace ecomm_app_mvc.Models
{
    public class RegisterUserViewModel
    {
        [Required(ErrorMessage = "Please enter the first name")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]

        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please enter a password")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = String.Empty;
    }
}
