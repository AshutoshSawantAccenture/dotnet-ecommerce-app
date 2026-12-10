using ecomm_app.dal_layer.models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm_app.dal_layer.models
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        public string? Address { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public UserRole Role { get; set; }
    }
}
