using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.RH
{
    public class IncidenciasController : Controller
    {
        private readonly IRepositorioIncidencias _repositorioIncidencias;

        public IncidenciasController(IRepositorioIncidencias repositorioIncidencias)
        {
            _repositorioIncidencias = repositorioIncidencias;
        }

        [HttpGet("RH/Incidencias/Incidencias")]
        public async Task<IActionResult> Incidencias()
        {
            var incidencias = await _repositorioIncidencias.ObtenerListado();
            return View(incidencias);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Incidencias incidencia)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioIncidencias.CrearAsync(incidencia);
                    return RedirectToAction(nameof(Incidencias));
                }
                return View(incidencia);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Incidencia: {ex.Message}");
                return View(incidencia);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var incidencia = await _repositorioIncidencias.ObtenerDetalleAsync(id);
            if (incidencia == null)
            {
                return NotFound();
            }
            return View(incidencia);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var incidencia = await _repositorioIncidencias.ObtenerDetalleAsync(id);
            if (incidencia == null)
            {
                return NotFound();
            }
            return View(incidencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioIncidencias.Eliminar(id);
                return RedirectToAction(nameof(Incidencias));
            }
            catch
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var incidencia = await _repositorioIncidencias.ObtenerDetalleAsync(id);
            if (incidencia == null)
            {
                return NotFound();
            }
            return View(incidencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Incidencias incidencia)
        {
            try
            {
                if (id != incidencia.IdIncidencia)
                {
                    return NotFound();
                }
                if (ModelState.IsValid)
                {
                    await _repositorioIncidencias.ModificarAsync(incidencia);
                    return RedirectToAction(nameof(Incidencias));
                }
                return View(incidencia);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la Incidencia: {ex.Message}");
                return View(incidencia);
            }
        }
    }
}
