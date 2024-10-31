using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Compras;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Compras
{
    public class DashBoardCompraController : Controller
    {
        // GET: DashBoardSolicitudesController
        private readonly IRepositorioencordencompra _repositoriocompras;

        public DashBoardCompraController(IRepositorioencordencompra repositorioCompras)
        {
            _repositoriocompras = repositorioCompras;
        }
            public async Task<ActionResult> Index()
        {
            DateTime fechafinal = DateTime.Now;
            DateTime fechainicial = DateTime.Now.AddDays(-30);
            var compras =await _repositoriocompras.ObtenerListadovfechas(fechainicial, fechafinal);
            var cuantas = compras.Count();
            ViewBag.Compras = cuantas;


            var comprascanceladas= await _repositoriocompras.ObtenerListadovfechasyestado(fechainicial, fechafinal,"Cancelada");
            var cuantascanceladas = comprascanceladas.Count();
            ViewBag.canceladas= cuantascanceladas;
            var comprasaceptadas = await _repositoriocompras.ObtenerListadovfechasyestado(fechainicial, fechafinal, "Autorizado");
            var cuantasaceptadas = comprasaceptadas.Count();
            ViewBag.aceptadas = cuantasaceptadas;
            var comprasRechazadas = await _repositoriocompras.ObtenerListadovfechasyestado(fechainicial, fechafinal, "Rechazado");
            var cuantasRechazadas = comprasRechazadas.Count();
            ViewBag.rechazadas = cuantasRechazadas;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> DatosAGraficar()
        {
            List<graficasolicitudes>? datos = await _repositoriocompras.ObtenerDatosGrafica();
            return Json(datos);
        }


    }
}
