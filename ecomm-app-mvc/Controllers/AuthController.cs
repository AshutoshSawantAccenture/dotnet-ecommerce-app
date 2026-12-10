using ecomm_app.dal_layer.repository;
using ecomm_app_mvc.Models;
using ecomm_app_mvc.Services;
using ecomm_app_mvc.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using ecomm_app.dal_layer.models;

namespace ecomm_app_mvc.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Call the service to register the user
                await _authService.RegisterUserAsync(model);
                return RedirectToAction("Login");
            }
            return View(model);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _authService.LoginUserAsync(model);
                if (result.Result)
                {
                    // Create claims for the authenticated user
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, result.UserDetails.UserId.ToString()),
                        new Claim(ClaimTypes.Name, result.UserDetails.FirstName+" "+result.UserDetails.LastName),
                        new Claim(ClaimTypes.Email, result.UserDetails.Email),
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = false
                        //true : the cookie will persist across browser sessions
                        //false : the cookie will be cleared when the browser is closed / session ends
                    };

                    //Creating login cookie
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme, 
                        principal,
                        authProperties
                    );

                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        public async Task<IActionResult> Profile()
        {
            UserProfile userProfile = new UserProfile();
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email);
            var user = await _authService.GetUserDetails(userIdClaim?.Value);

            userProfile.UserId = user.Id;
            userProfile.FirstName = user.FirstName;
            userProfile.LastName = user.LastName;
            userProfile.Email = user.Email;
            userProfile.PhoneNumber = user.PhoneNumber;
            userProfile.Role = user.Role;

            return View(userProfile);
        }
    }
}
