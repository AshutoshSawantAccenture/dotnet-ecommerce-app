namespace ecomm_app_mvc.Models
{
    public class LoginResultModel
    {
        public bool Result { get; set; } = false;
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = "Login Successful";
        public UserProfile UserDetails { get; set; } = new UserProfile();
    }
}
