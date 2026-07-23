using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    public class StudentMvcController : Controller
    {
        public IActionResult Index() => View("~/Views/Student/Index.cshtml");
        public IActionResult MyClasses() => RedirectToAction("Index", "Class");
        public IActionResult MyMaterials() => View("~/Views/Student/MyMaterials.cshtml");
        public IActionResult Progress() => View("~/Views/Student/Progress.cshtml");
    }
}
