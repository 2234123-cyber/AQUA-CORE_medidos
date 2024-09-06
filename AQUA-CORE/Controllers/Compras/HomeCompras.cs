using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Compras
{
    public class HomeCompras : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
