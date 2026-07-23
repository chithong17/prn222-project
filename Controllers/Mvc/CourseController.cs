using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly ILessonService _lessonService;
        private readonly IOverviewService _overviewService;
        private readonly IUserService _userService;
        private readonly ILogger<CourseController> _logger;

        public CourseController(
            ICourseService courseService,
            ILessonService lessonService,
            IOverviewService overviewService,
            IUserService userService,
            ILogger<CourseController> logger)
        {
            _courseService = courseService;
            _lessonService = lessonService;
            _overviewService = overviewService;
            _userService = userService;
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
                _logger.LogError($"Error loading courses: {ex.Message}");
                return View(new List<Fapanese.Models.DTOs.Response.CourseResponse>());
            }
        }

        public async Task<IActionResult> Detail(string code)
        {
            try
            {
                var course = await _courseService.GetByCodeAsync(code);
                if (course == null) return NotFound();

                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading course detail: {ex.Message}");
                return NotFound();
            }
        }

        [Authorize]
        public async Task<IActionResult> Enroll(long courseId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                // TODO: Implement enrollment logic

                TempData["Success"] = "Ghi danh khóa học thành công!";
                return RedirectToAction("Detail");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error enrolling in course: {ex.Message}");
                TempData["Error"] = "Lỗi ghi danh khóa học.";
                return RedirectToAction("Index");
            }
        }

        [Authorize]
        public async Task<IActionResult> LessonView(long lessonId)
        {
            try
            {
                var lesson = await _lessonService.GetByIdAsync(lessonId);
                if (lesson == null) return NotFound();
                return View(lesson);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading lesson: {ex.Message}");
                return NotFound();
            }
        }
    }

    public class CourseDetailViewModel
    {
        public Fapanese.Models.DTOs.Response.CourseResponse Course { get; set; } = null!;
        public List<Fapanese.Models.DTOs.Response.LessonResponse> Lessons { get; set; } = new();
        public List<Fapanese.Models.DTOs.Response.OverviewResponse> Overviews { get; set; } = new();
    }
}
