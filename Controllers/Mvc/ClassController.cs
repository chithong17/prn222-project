using Fapanese.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    // NOTE: Auth is handled client-side via JWT stored in localStorage.
    // We do NOT use [Authorize] here because this project uses Bearer tokens,
    // not cookie-based sessions. Role detection is done via JS in the view.
    [Authorize]
    public class ClassController : Controller
    {
        private readonly IClassCourseService _svc;
        public ClassController(IClassCourseService svc) => _svc = svc;

        public IActionResult Index()
        {
            ViewData["Title"] = "Lớp học";
            return View();
        }

        public async Task<IActionResult> Detail(long id)
        {
            var cls = await _svc.GetByIdAsync(id);
            if (cls == null) return NotFound();
            ViewData["Title"] = $"Lớp {cls.ClassName}";
            return View(cls);
        }
    }
}
