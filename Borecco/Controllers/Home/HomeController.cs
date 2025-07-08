using Microsoft.AspNetCore.Mvc;

namespace Borecco.Controllers.Home
{
    [Controller]
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Json(new { message = "Hello World" });
        }
    }
}
