using Microsoft.AspNetCore.Mvc;

namespace WebSiteMonitoring.Controllers
{
    public class DashboardController : Controller
    {
        [Route("dashboard")]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [Route("dashboard/sites")]
        [HttpGet]
        public IActionResult Sites()
        {
            return View();
        }
        [Route("dashboard/reports")]
        [HttpGet]
        public IActionResult Reports()
        {
            return View();
        }
    }
}
