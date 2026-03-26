using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phierma_homes.Models;
using phierma_homes.Services;
using phierma_homes.Services.Interface;
using System.Security.Claims;

namespace phierma_homes.Controllers
{
    public class AccountController : Controller
    {
        public readonly IAccountService _accountService;
        public AccountController(IAccountService accountService) 
        {
            _accountService = accountService;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel req)
        {
            var result = _accountService.validateUser(req);

            if (result != null)
            {

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, result.Email),
                        new Claim(ClaimTypes.Role, result.Role) // "Admin" or "Inputter"
                    };

                    var identity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme
                    );

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(identity)
                    );

                return RedirectToAction("Index", "Admin");
            }

            TempData["Error"] = "Invalid username or password!";
            return View();
        }


        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgetPassword(string email)
        {
            return View();
        }
    }
}
