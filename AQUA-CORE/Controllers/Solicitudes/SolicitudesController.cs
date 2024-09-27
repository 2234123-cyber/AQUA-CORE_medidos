using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Solicitudes
{
    public class SolicitudesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
