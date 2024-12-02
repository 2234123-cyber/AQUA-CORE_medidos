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
              // Suponiendo que tienes un repositorio o contexto para usuarios
                var totalUsuarios = await _repositorioUsuario.ObtenerTotalUsuarios(); // Método para obtener el total de usuarios
                
                ViewBag.TotalUsuarios = totalUsuarios; // Asignamos el total de usuarios al ViewBag
           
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
