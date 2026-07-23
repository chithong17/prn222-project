using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    public class MaterialController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult MyMaterials() => View();
        public IActionResult Submit(long materialId, long classId) => View();
    }
}
