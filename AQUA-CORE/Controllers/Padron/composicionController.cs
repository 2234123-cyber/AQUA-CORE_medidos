using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models.Padron;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Padron
{
    public class ComposicionController : Controller
    {
        private readonly IRepositorioUsuario _repositorioVUsuario;
        private readonly IRepositorioComposicion _repositorioComposicion;

        public ComposicionController(IRepositorioUsuario repositorioVUsuario, IRepositorioComposicion repositorioComposicion)
        {
            _repositorioVUsuario = repositorioVUsuario;
            _repositorioComposicion = repositorioComposicion;
        }

        [HttpGet("composicion/Index")]
        public IActionResult Index()
         {
          
            return View(  );
        }
         
        public async Task<IActionResult> ComposicionColonia(  string colonia = "" )
        {
            var composiciones = await _repositorioComposicion.ObtenerTodas(colonia);

            if (composiciones == null || composiciones.Count == 0)
            {
                ViewBag.Message = "No se encontraron composiciones.";
            }

            return View(composiciones);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var composicion = await _repositorioComposicion.ObtenerPorId(id.Value);

            if (composicion == null)
            {
                return NotFound();
            }

            return View(composicion);
        }

        public async Task<IActionResult> Listado()
        {
            var usuarios = await _repositorioVUsuario.ObtenerListado();
            return View(usuarios);
        }
    }
}
