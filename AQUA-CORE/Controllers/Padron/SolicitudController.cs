using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Padron
{
    public class SolicitudController : Controller
    {
        [HttpGet("Solicitud/Index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
