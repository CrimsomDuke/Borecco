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
            return Json(new { message = "Welcome to BoreccoAPI" });
        }
    }
}
