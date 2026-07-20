using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    public class SpeakingController : Controller
    {
        public IActionResult Test(long id) => View((object)id);
    }
}
