using Microsoft.AspNetCore.Mvc;
using phierma_homes.Data;
using phierma_homes.Models;
using phierma_homes.Services;
//using phierma_homes.Services.Property;
using phierma_homes.Services.User;

namespace phierma_homes.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IUserService _userService;


        public UserController(AppDbContext context, IWebHostEnvironment env, IUserService userService)
        {
            _context = context;
            _env = env;
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Users()
        {
            var vm = new UserViewModel
            {
                UsersList = await _userService.GetAllAsync()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Users(UserViewModel model)
        {
            ModelState.Remove("User.ImagePath");
            ModelState.Remove("User.PasswordHash");
            ModelState.Remove("User.UpdatedAt");


            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Something went wrong!";

                return View(model);
            }

            if(model.User.Password != model.User.ConfirmPassword)
            {
                TempData["Message"] = "Passwords do not match!";
            }

            if (string.IsNullOrWhiteSpace(model.User.Password))
            {
                TempData["Message"] = "Password is required!";

            }

            var res = await _userService.CreateAsync(model.User);

            if (res != null)
            {
                TempData["Message"] = "User added successfully!";
            }
            else
            {
                TempData["Error"] = "Fail to Add User";
            }

            model.UsersList = await _userService.GetAllAsync();
            return RedirectToAction("Users");
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            var viewModel = new UserViewModel
            {
                User = user,
                UsersList = await _userService.GetAllAsync()
            };
            return View("Users", viewModel); // 👈 reloads same page
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(UserViewModel model)
        {
            var updatedUser = await _userService.UpdateAsync(model.User);

            if (updatedUser != null)
                TempData["Message"] = "User updated successfully!";
            else
                TempData["Error"] = "Failed to update user.";

            return RedirectToAction("Users");
        }

        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteAsync(id);

            if (result)
                TempData["Message"] = "User deleted successfully!";
            else
                TempData["Error"] = "Failed to delete user.";

            return RedirectToAction("Users");
        }
    }
}
