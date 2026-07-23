using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    public class GrammarController : Controller { public IActionResult Index() => View(); }

    [Authorize]
    public class VocabularyController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Practice() => View();
        public IActionResult Favorites() => View();
    }
    [Authorize]
    public class QuestionController : Controller { public IActionResult Index() => View(); }

    [Authorize]
    public class OverviewController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Part(long id) => View();
    }
}
