using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.AdminCatalog
{
    public class AdministracionController : Controller
    {
        // GET: AdministracionController
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


    }
}
