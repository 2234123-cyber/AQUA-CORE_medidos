using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models.Padron;
using System.Threading.Tasks;
using System.Collections.Generic;
using AQUA_CORE.Models;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace AQUA_CORE.Controllers.Padron
{
    public class ComposicionController : Controller
    {
      
        private readonly IRepositorioUsuario _repositorioVUsuario;
        private readonly IRepositorioComposicion _repositorioComposicion;

        public ComposicionController(IRepositorioUsuario repositorioVUsuario, IRepositorioComposicion repositorioComposicion )
        {
            _repositorioVUsuario = repositorioVUsuario;
            _repositorioComposicion = repositorioComposicion;
           
        }

        [HttpGet("composicion/Index")]
        public IActionResult Index()
        {
            return View();
        }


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

        public async Task<IActionResult> composiciongiro()
        {
            var usuarios = await _repositorioComposicion.ObtenerTodosGiros();
            return View(usuarios);
        }
        public async Task<IActionResult> ComposicionColonia(string colonia = "")
        {
            List<composicioncolonia> composiciones = await _repositorioComposicion.ObtenerTodas(colonia);

            if (composiciones == null || composiciones.Count == 0)
            {
                ViewBag.Message = "No se encontraron composiciones para la colonia especificada.";
            }

            return View(composiciones);
        }

        public async Task<IActionResult> ComposicionCuota(string cuota = "")
        {
            List<composicioncuota> composiciones = await _repositorioComposicion.ObtenerTODO(cuota);

            if (composiciones == null || composiciones.Count == 0)
            {
                ViewBag.Message = "No se encontraron composiciones para la cuota especificada.";
            }

            return View(composiciones);

        }

     





    }
}
