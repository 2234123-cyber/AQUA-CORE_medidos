using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class RHController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
