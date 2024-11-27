using AQUA_CORE.Servicios.solicitudes;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Solicitudes
{
    public class DashBoardSolicitudesController : Controller
    {
        // GET: DashBoardSolicitudesController
        private readonly IRepositorioSolicitudUsuario _repositorioSolicitud;

        public DashBoardSolicitudesController(IRepositorioSolicitudUsuario repositorioSolicitud)
        {
            _repositorioSolicitud = repositorioSolicitud;
        }
            public async Task<ActionResult> Index()
        {
            DateTime fechafinal = DateTime.Now;
            DateTime fechainicial = DateTime.Now.AddDays(-30);
            var solicitudes =await _repositorioSolicitud.ObtenerListadovfechas(fechainicial, fechafinal);
            var cuantas = solicitudes.Count();
            ViewBag.Solicitudes = cuantas;


            var solicitudescanceladas= await _repositorioSolicitud.ObtenerListadovfechasyestado(fechainicial, fechafinal,"Cancelada");
            var cuantascanceladas = solicitudescanceladas.Count();
            ViewBag.canceladas= cuantascanceladas;
            var solicitudesaceptadas = await _repositorioSolicitud.ObtenerListadovfechasyestado(fechainicial, fechafinal, "Autorizado");
            var cuantasaceptadas = solicitudesaceptadas.Count();
            ViewBag.aceptadas = cuantasaceptadas;
            var solicitudesRechazadas = await _repositorioSolicitud.ObtenerListadovfechasyestado(fechainicial, fechafinal, "Rechazado");
            var cuantasRechazadas = solicitudesRechazadas.Count();
            ViewBag.rechazadas = cuantasRechazadas;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> DatosAGraficar()
        {
            List<graficasolicitudes>? datos = await _repositorioSolicitud.ObtenerDatosGrafica();
            return Json(datos);
        }


    }
}
