using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Compras
{
    public class HomeCompras : Controller
    {
        //[HttpGet("HomeCompras/Index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
