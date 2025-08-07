using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Borecco.Controllers.Home
{
    [ApiController]
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger) { 
            _logger = logger;
        }

        [HttpGet]
        [Route("api/")]
        public IActionResult Index()
        {
            _logger.LogInformation("Hallo");
            return Json(new { message = "Hello World", userId = "" });
        }

        [HttpGet("api/[action]")]
        [Authorize]
        public IActionResult TestToken()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString();

            return Ok(new { userId = userId });
        }
    }
}
