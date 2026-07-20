using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    public class ScheduleController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Thời khóa biểu";
            return View();
        }
    }
}
