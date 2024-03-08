using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class SituacionController : Controller
    {
        private readonly IRepositorioSituacion repositorioSituacion;

        public SituacionController(IRepositorioSituacion repositorioSituaciones)
        {
            this.repositorioSituacion = repositorioSituaciones;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoSituaciones = await repositorioSituacion.ObtenerListado();
            var elementosPag = listadoSituaciones.Skip((page - 1) * pageSize).Take(pageSize);

            // Paginación
            int count = listadoSituaciones.Count(); // Número total de elementos
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(elementosPag);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Situacion modeloSituacion)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloSituacion);
            }

            await repositorioSituacion.CrearAsync(modeloSituacion);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string clave)
        {
            if (clave == null)
            {
                return NotFound();
            }

            var situacionDetalle = await repositorioSituacion.ObtenerDetalleAsync(clave);

            if (situacionDetalle == null)
            {
                return NotFound();
            }

            return View(situacionDetalle);
        }

        public async Task<IActionResult> Editar(string clave)
        {
            if (clave == null)
            {
                return NotFound();
            }

            var situacion = await repositorioSituacion.ObtenerDetalleAsync(clave);

            if (situacion == null)
            {
                return NotFound();
            }

            return View(situacion);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(string clave, Situacion modeloSituacion)
        {
            if (clave != modeloSituacion.Clave)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloSituacion);
            }

            await repositorioSituacion.ModificarAsync(modeloSituacion);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Eliminar(string clave)
        {
            if (clave == null)
            {
                return NotFound();
            }

            await repositorioSituacion.EliminarAsync(clave);

            return RedirectToAction("Index");
        }
    }
}
