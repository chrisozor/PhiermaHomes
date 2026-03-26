using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using phierma_homes.Data;
using phierma_homes.Models;
using phierma_homes.Services;
using phierma_homes.Services.Interface;
using phierma_homes.Services.User;

namespace phierma_homes.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IPropertyService _propertyService;
        private readonly IUserService _userService;
        private readonly ISettingService _settingService;


        public AdminController(AppDbContext context, IWebHostEnvironment env, IPropertyService propertyService, IUserService userService, ISettingService settingService)
        {
            _context = context;
            _env = env;
            _propertyService = propertyService;
            _userService = userService;
            _settingService = settingService;
        }

        public async Task<IActionResult> Index()
        {
            //var properties = await _context.Property.ToListAsync();
            //return View(properties);
            return View();
        }

        public async Task<IActionResult> Properties(int page = 1, int pageSize = 10)
        {
            var properties = await _propertyService.GetAllPropertyAsync(page, pageSize);

            return View(properties);
        }

        public IActionResult Create()
        {
            return View(new Properties());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Properties model, List<IFormFile> MediaFiles)
        {
            //if (!ModelState.IsValid)
            //    return View(model);

            foreach (var file in MediaFiles)
            {
                if (file.ContentType.StartsWith("image/") && file.Length > 15 * 1024 * 1024)
                {
                    TempData["Error"] = "Image size must not exceed 15MB.";
                    return View();
                }

                if (file.ContentType.StartsWith("video/") && file.Length > 20 * 1024 * 1024)
                {
                    TempData["Error"] = "Video size must not exceed 10MB.";
                    return View();
                }
            }

            var res = await _propertyService.CreateAsync(model, MediaFiles);

            if (res != null)
            {
                TempData["Message"] = "Property added successfully!";
            }
            else
            {
                TempData["Error"] = "Fail to Add Property";
            }

            return RedirectToAction("Properties");
        }


        public async Task<IActionResult> Edit(int id)
        {
            var res = await _propertyService.GetByIdAsync(id);
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Properties model, List<IFormFile>? MediaFiles)
        {
            var updatedProperty = await _propertyService.UpdateAsync(model, MediaFiles);

            if (updatedProperty != null)
                TempData["Message"] = "Property updated successfully!";
            else
                TempData["Error"] = "Failed to update property.";

            return RedirectToAction("Properties");
        }

        public async Task<IActionResult> Delete(int id)
        {
              var result = await _propertyService.DeleteAsync(id);

            if (result)
                TempData["Message"] = "Property deleted successfully!";
            else
                TempData["Error"] = "Failed to delete Property.";

            return RedirectToAction(nameof(Properties));
        }

        public async Task<IActionResult> Details(int id)
        {
            var property = await _context.Property.FindAsync(id);
            if (property == null) return NotFound();
            return View(property);
        }

        public async Task<IActionResult> SweetDeals()
        {
            return View();
        }

        public async Task<IActionResult> SetBackGroundImage()
        {
            var properties = await _settingService.GetAllbackgroundImageAsync();

            return View(properties);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetBackGroundImage(IFormFile ImageFile)
        {
            
            var properties = await _settingService.AddBackgroundImage(ImageFile);
            return RedirectToAction("SetBackGroundImage");
        }
    }
}

