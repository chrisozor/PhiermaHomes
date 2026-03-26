using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phierma_homes.Enums;
using phierma_homes.Models;
using phierma_homes.Services;
using phierma_homes.Services.Interface;
using phierma_homes.Services.User;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace phierma_homes.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPropertyService _propertyService;
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;

        public HomeController(ILogger<HomeController> logger, IPropertyService propertyService, IUserService userService, INotificationService notificationService)
        {
            _logger = logger;
            _propertyService = propertyService;
            _userService = userService;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index(string keyword, int page = 1, int pageSize = 8, ListingType? ListingType = null, string location = null, decimal? maxPrice = null, string type = null, string title = null, string propertyRef = null)
        {
            var properties = await _propertyService.GetAllAsync(keyword, page, pageSize, ListingType, location, maxPrice, type, title, propertyRef);

            return View(properties);
        }

        public async Task<IActionResult> Buy(string keyword, int page = 1, int pageSize = 10, ListingType? ListingType = ListingType.Buy, string location = null, decimal? maxPrice = null, string type = null, string title = null, string propertyRef = null)
        {
            var properties = await _propertyService.GetAllAsync(keyword, page, pageSize, ListingType, location, maxPrice, type, title, propertyRef);

            return View(properties);
        }

        public async Task<IActionResult> Rent(string keyword, int page = 1, int pageSize = 10, ListingType? ListingType = ListingType.Rent, string location = null, decimal? maxPrice = null, string type = null, string title = null, string propertyRef = null)
        {
            var properties = await _propertyService.GetAllAsync(keyword, page, pageSize, ListingType, location, maxPrice, type, title, propertyRef);

            return View(properties);
        }
        public IActionResult News()
        {
            return View();
        }
        public async Task<IActionResult> AboutUs()
        {
            var vm = new UserViewModel
            {
                UsersList = await _userService.GetAllAsync()
            };
            return View(vm);
        }
        public IActionResult commercials()
        {
            return View();
        }
        public async Task<IActionResult> Description(int Id)
        {
            var vm = await _propertyService.GetdescriptionByIdAsync(Id);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Description(PropertyEnquiryViewModel model)
        {

            // Access values
            var sent = _notificationService.SendEnquiryEmail(model);
            return RedirectToAction(nameof(Description), new { id = model.Id });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Enquiry()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enquiry(PropertyEnquiryViewModel model)
        {

            // Access values
            var sent = _notificationService.SendEnquiryEmail(model);

            return RedirectToAction(nameof(Enquiry));
        }
    }
}
