using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Ventas
{
    public class HomeVentas : Controller
    {
        //[HttpGet("HomeCompras/Index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
