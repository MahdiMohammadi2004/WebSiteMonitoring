using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebSiteMonitoring.Controllers
{
    public class DashboardController : Controller
    {

        [Route("dashboard")]
        [HttpGet]
        [SwaggerIgnore]
        public IActionResult Index()
        {
            return View();
        }


        [Route("dashboard/sites")]
        [HttpGet]
        [SwaggerIgnore]
        public IActionResult Sites()
        {
            return View();
        }


        [Route("dashboard/reports")]
        [HttpGet]
        [SwaggerIgnore]
        public IActionResult Reports()
        {
            return View();
        }
    }
}
