using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    public class ExamController : Controller
    {
        public IActionResult Middle(long id) => View();
        public IActionResult Final(long id) => View();
        public IActionResult Results() => View();
    }
}
