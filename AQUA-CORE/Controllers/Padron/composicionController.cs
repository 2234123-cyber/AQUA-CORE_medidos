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
            return View();
        }

        // public async Task<IActionResult> ComposicionColonia(  string colonia )
        // {
        //    var composiciones = await _repositorioComposicion.ObtenerTodas("");
        //  return View(composiciones);
        // }

        //  public async Task<IActionResult> Details(int? id)
        //{
        // if (id == null)
        // {
        //return NotFound();
        // }

        // var composicion = await _repositorioComposicion.ObtenerPorId(id.Value);

        //  if (composicion == null)
        //   {
        //return NotFound();
        //   }

        //   return View(composicion);
        //  }

        public async Task<IActionResult> ListadoXcomunidad()
        {
            var usuarios = await _repositorioComposicion.ObtenerListadoXcomunidad();
            return View(usuarios);
        }

        public async Task<IActionResult> Listadoportarifa()
        {
            var usuarios = await _repositorioComposicion.ObtenerListadoportarifa();
            return View(usuarios);
        }

        public async Task<IActionResult> ListadoXDiametro()
        {
            var usuarios = await _repositorioComposicion.ListadoXDiametro();
            return View(usuarios);
        }
    }
}
