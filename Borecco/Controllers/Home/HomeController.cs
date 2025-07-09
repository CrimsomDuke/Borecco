using Microsoft.AspNetCore.Mvc;

namespace Borecco.Controllers.Home
{
    [Controller]
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger) { 
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            _logger.LogInformation("Hallo");
            return Json(new { message = "Hello World" });
        }
    }
}
