using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios; // Asegúrate de importar el espacio de nombres del servicio
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Controllers.Padron
{
    public class composicionController : Controller
    {
        private readonly IRepositorioUsuario _repositorioVUsuario;

        public composicionController(IRepositorioUsuario repoVUsuario)
        {
            _repositorioVUsuario = repoVUsuario;
        }
        [HttpGet("composicion/Index")]
        public IActionResult Index()
        {
            // Obtener listado de usuarios desde el servicio


            // Pasar los datos a la vista
            return View();
        }

        public async Task<IActionResult> Listado()
        {
            // Obtener listado de usuarios desde el servicio
            var usuarios = await _repositorioVUsuario.ObtenerListado();

            // Mapear a ViewModel si es necesario


            return View(usuarios);
        }
    }
}
