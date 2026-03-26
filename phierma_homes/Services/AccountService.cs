using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using phierma_homes.Data;
using phierma_homes.Models;
using System.Security.Claims;

namespace phierma_homes.Services.User
{
    public class AccountService : IAccountService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AccountService(AppDbContext context, IConfiguration configuration) 
        {
            _context = context;
            _configuration = configuration;
        }
        public UserProfile validateUser(LoginViewModel product)
        {
            var key = _configuration["Secret"];
            if (product.Username == "adminaccess@phiermahomes.com" && product.Password == key)
            {
                var adminUser = new UserProfile()
                {
                    Role = 1.ToString(),
                    Email = "adminaccess@phiermahomes.com",
                };
                return adminUser;
            }

            var user = _context.UserProfile
                .FirstOrDefault(x => x.Email == product.Username && x.IsActive == true);

            if (user == null)
            {
                return null;
            }

            var hasher = new PasswordHasher<UserProfile>();

            var result = hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                product.Password
            );

            return result == PasswordVerificationResult.Success ? user : null;

        }
    }
}
