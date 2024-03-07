using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

using System.Collections.Generic;


namespace AQUA_CORE.Controllers
{
    public class RutasController : Controller
    {
        private readonly IRepositorioRutas repositorioRutas;

        public RutasController(IRepositorioRutas repositorioRutas)
        {
            this.repositorioRutas = repositorioRutas;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoRutas = await repositorioRutas.ObtenerListado();
            var elementosPag = listadoRutas.Skip((page - 1) * pageSize).Take(pageSize);

            // Paginación
            int count = listadoRutas.Count(); // Número total de elementos
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(elementosPag);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Rutas modeloRuta)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloRuta);
            }

            await repositorioRutas.CrearAsync(modeloRuta);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositorioRutas.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }
       
        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositorioRutas.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(string id, Rutas modeloRuta)
        {
            if (id != modeloRuta.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloRuta);
            }

            await repositorioRutas.ModificarAsync(modeloRuta);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await repositorioRutas.EliminarAsync(id);

            return RedirectToAction("Index");
        }
    }
}
