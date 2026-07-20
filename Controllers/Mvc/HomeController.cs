using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    public class HomeController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ICourseService courseService, ILogger<HomeController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var courses = await _courseService.GetAllAsync();
                return View(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading home page: {ex.Message}");
                return View(new List<Fapanese.Models.DTOs.Response.CourseResponse>());
            }
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View(new ErrorViewModel { RequestId = requestId });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

