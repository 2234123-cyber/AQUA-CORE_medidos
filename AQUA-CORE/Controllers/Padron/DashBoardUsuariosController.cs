using AQUA_CORE.Servicios;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Padron
{
    public class DashBoardUsuariosController : Controller
    {
        private readonly IRepositorioUsuario _repositorioUsuario;

        public DashBoardUsuariosController (IRepositorioUsuario repositorioUsuario)
        {
            _repositorioUsuario = repositorioUsuario;
        }



        // GET: DashBoardUsuariosController
        public async Task<ActionResult> Index()
        {
            // Obtener el total de usuarios desde el repositorio
            var totalUsuarios = await _repositorioUsuario.ObtenerTotalUsuarios();

            // Consultar datos de la tabla (Descripción, Cuota y Cuantos) desde otro repositorio o servicio
            var datosTabla = await _repositorioUsuario.ObtenerDatosTablaAsync(); // Este método debe retornar los datos de la tabla desde la BD

            // Asignamos los datos al ViewBag para pasarlos a la vista
            ViewBag.TotalUsuarios = totalUsuarios;
            ViewBag.DatosTabla = datosTabla;

            return View();
        }



        [HttpGet]
        public async Task<IActionResult> DatosAGraficar()
        {
            List<graficausuarios>? datos = await _repositorioUsuario.ObtenerDatosGrafica();
            return Json(datos);
        }
    }
}
