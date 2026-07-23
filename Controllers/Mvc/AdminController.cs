using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    // MVC shells are also protected here; view scripts still enforce the matching
    // client-side redirects for token-based navigation.
    [Authorize(Roles = "ROLE_ADMIN,ROLE_LECTURER")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly ICourseService _courseService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IUserService userService,
            ICourseService courseService,
            ILogger<AdminController> logger)
        {
            _userService = userService;
            _courseService = courseService;
            _logger = logger;
        }

        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var courses = await _courseService.GetAllAsync();
                if (!User.IsInRole("ROLE_ADMIN"))
                {
                    return View(new AdminDashboardViewModel
                    {
                        TotalCourses = courses.Count
                    });
                }

                var users = await _userService.GetAllAsync();

                var model = new AdminDashboardViewModel
                {
                    TotalUsers = users.Count,
                    TotalCourses = courses.Count,
                    TotalStudents = users.Count(u => u.Roles.Contains("STUDENT")),
                    TotalLecturers = users.Count(u => u.Roles.Contains("LECTURER"))
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading admin dashboard: {ex.Message}");
                return View(new AdminDashboardViewModel());
            }
        }

        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Students()
        {
            try
            {
                var users = await _userService.GetAllAsync();
                var students = users.Where(u => u.Roles.Contains("STUDENT")).ToList();
                return View(students);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading students: {ex.Message}");
                return View(new List<Fapanese.Models.DTOs.Response.UserResponse>());
            }
        }

        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Lecturers()
        {
            try
            {
                var users = await _userService.GetAllAsync();
                var lecturers = users.Where(u => u.Roles.Contains("LECTURER")).ToList();
                return View(lecturers);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading lecturers: {ex.Message}");
                return View(new List<Fapanese.Models.DTOs.Response.UserResponse>());
            }
        }

        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> Courses()
        {
            try
            {
                var courses = await _courseService.GetAllAsync();
                return View(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading courses: {ex.Message}");
                return View(new List<Fapanese.Models.DTOs.Response.CourseResponse>());
            }
        }

        // Grammar management page
        public IActionResult Grammar() => View();

        // Vocabulary management page
        public IActionResult Vocabulary() => View();

        // LessonParts management page
        public IActionResult LessonParts() => View();

        // Class management page
        [Authorize(Roles = "ROLE_ADMIN")]
        public IActionResult Classes() => View();

        // Overview exam management page
        public IActionResult Exams() => View();

        // API documentation page
        [HttpGet("/admin/api-docs")]
        [Authorize(Roles = "ROLE_ADMIN")]
        public IActionResult ApiDocs() => Redirect("/swagger");

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> ActivateUser(Guid userId)
        {
            try
            {
                await _userService.UpdateStatusAsync(userId.ToString(), 3); // 3 = Active
                TempData["Success"] = "K\u00edch ho\u1ea1t ng\u01b0\u1eddi d\u00f9ng th\u00e0nh c\u00f4ng!";
                return RedirectToAction("Students");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error activating user: {ex.Message}");
                TempData["Error"] = "L\u1ed7i k\u00edch ho\u1ea1t ng\u01b0\u1eddi d\u00f9ng.";
                return RedirectToAction("Students");
            }
        }

        [HttpPost]
        [Authorize(Roles = "ROLE_ADMIN")]
        public async Task<IActionResult> DeactivateUser(Guid userId)
        {
            try
            {
                await _userService.DeleteAsync(userId);
                TempData["Success"] = "V\u00f4 hi\u1ec7u h\u00f3a ng\u01b0\u1eddi d\u00f9ng th\u00e0nh c\u00f4ng!";
                return RedirectToAction("Students");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deactivating user: {ex.Message}");
                TempData["Error"] = "L\u1ed7i v\u00f4 hi\u1ec7u h\u00f3a ng\u01b0\u1eddi d\u00f9ng.";
                return RedirectToAction("Students");
            }
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalStudents { get; set; }
        public int TotalLecturers { get; set; }
    }
}
