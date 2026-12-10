using ecomm_app.dal_layer;
using ecomm_app.dal_layer.interfaces;
using ecomm_app.dal_layer.models;
using ecomm_app.dal_layer.UnitOfWork;
using ecomm_app_mvc.Models;
using ecomm_app_mvc.Services.Interfaces;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.Identity;

namespace ecomm_app_mvc.Services
{
    public class AuthService : IAuthService
    {
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _passwordHasher = new PasswordHasher<User>();
            _unitOfWork = unitOfWork;
        }

        public async Task<User?> GetUserDetails(string email)
        {
            return await _unitOfWork.UserRepository.GetByEmailAsync(email);
        }

        public async Task<bool> RegisterUserAsync(RegisterUserViewModel user)
        {
            //Checking if the user already exists in the database by email
            if (await _unitOfWork.UserRepository.GetByEmailAsync(user.Email) != null)
            {
                return false; 
            }

            User newUser = new User
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                PasswordHash = HashPassword(user),
            };
            await _unitOfWork.UserRepository.AddAsync(newUser);
            _unitOfWork.Commit();

            return true;
        }

        public async Task<LoginResultModel> LoginUserAsync(LoginUserViewModel user)
        {
            //Checking if the user exists in the database by email
            LoginResultModel result = new LoginResultModel();
            var existingUser = await _unitOfWork.UserRepository.GetByEmailAsync(user.Email);
            if (existingUser == null)
            {
                result.ErrorMessage = "User not found!";
                return result; // User not found
            }
            if (VerifyPassword(existingUser, user.Password))
            {
                result.Result = true;
                result.UserDetails = new UserProfile
                {
                    UserId = existingUser.Id,
                    FirstName = existingUser.FirstName,
                    LastName = existingUser.LastName,
                    Email = existingUser.Email,
                    PhoneNumber = existingUser.PhoneNumber,
                    Role = existingUser.Role
                };
            }
            else
            {
                result.ErrorMessage = "Wrong Password!";
            }
            return result;
        }

        //Helper methods -----------------------------------------------------
        //Helper method to hash the password
        private string HashPassword(RegisterUserViewModel user)
        {
            var userInfoForHashing = new User
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };
            string hashedPassword = _passwordHasher.HashPassword(userInfoForHashing, user.Password);
            return hashedPassword;
        }

        //Helper method to verify the password
        private bool VerifyPassword(User existingUser, string password)
        {
            var verificationResult = _passwordHasher.VerifyHashedPassword(existingUser, existingUser.PasswordHash, password);
            return verificationResult == PasswordVerificationResult.Success;
        }
    }
}
