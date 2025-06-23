using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.GC
{
    public class DashBoardGCController : Controller
    {
        private readonly IRepositorioGC _repositorioGC;

        public DashBoardGCController(IRepositorioGC repositorioGC)
        {
            _repositorioGC = repositorioGC;
        }

        // GET: DashBoardGC/Index
        public async Task<IActionResult> Index()
        {
            var totalCorrespondencias = await _repositorioGC.ObtenerTotalCorrespondencias();
            ViewBag.TotalCorrespondencias = totalCorrespondencias;

            return View();
        }

        // GET: DashBoardGC/DatosPorFechaYEstado
        [HttpGet]
        public async Task<IActionResult> DatosPorFechaYEstado()
        {
            var datos = await _repositorioGC.ObtenerDatosPorFechaYEstadoAsync();

            // Formatear los datos para JavaScript (Chart.js espera fechas en formato ISO)
            var datosFormateados = datos.Select(d => new
            {
                Fecha = d.Fecha.ToString("yyyy-MM-dd"),
                Estado = d.Estado,
                Total = d.Total
            });

            return Json(datosFormateados);
        }
    }
}
