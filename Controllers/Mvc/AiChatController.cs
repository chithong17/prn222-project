using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fapanese.Controllers.Mvc
{
    [Authorize]
    [Route("ai-chat")]
    public class AiChatController : Controller
    {
        [HttpGet("")]
        public IActionResult Index() => View();
    }
}
