using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios; // Asegúrate de importar el espacio de nombres del servicio
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Controllers.Padron
{
    public class PadronController : Controller
    {
        private readonly IRepositorioUsuario _repositorioVUsuario;

        public PadronController(IRepositorioUsuario repoVUsuario)
        {
            _repositorioVUsuario = repoVUsuario;
        }
        [HttpGet("Padron/Index")]
        public IActionResult Index()
        {
            // Obtener listado de usuarios desde el servicio


            // Pasar los datos a la vista
            return View();
        }

        public async Task<IActionResult> Listado()
        {
            // Obtener listado de usuarios desde el servicio
            var usuarios = await _repositorioVUsuario.ObtenerListadoAsync();

            // Mapear a ViewModel si es necesario


            return View(usuarios);
        }
    }
}
