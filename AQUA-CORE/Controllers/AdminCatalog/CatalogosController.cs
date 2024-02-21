using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.AdminCatalog
{
    public class CatalogosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
