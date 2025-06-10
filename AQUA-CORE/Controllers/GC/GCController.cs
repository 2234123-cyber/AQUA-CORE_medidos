using AQUA_CORE.Models.GC;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.GC
{
    public class GCController : Controller
    {
        private readonly IRepositorioGC _repositorioCorrespondencia;

        public GCController(IRepositorioGC repositorioCorrespondencia)
        {
            _repositorioCorrespondencia = repositorioCorrespondencia;
        }

        // GET: Correspondencia/Index
        [HttpGet("GC/Index")]
        public async Task<IActionResult> Index()
        {
            var correspondencias = await _repositorioCorrespondencia.ObtenerListado();
            return View(correspondencias);
        }

        // GET: Correspondencia/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
            if (correspondencia == null)
            {
                return NotFound();
            }
            return View(correspondencia);
        }

        // GET: Correspondencia/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Correspondencia/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Correspondencia correspondencia)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioCorrespondencia.CrearAsync(correspondencia);
                    return RedirectToAction(nameof(Index));
                }
                return View(correspondencia);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la correspondencia: {ex.Message}");
                return View(correspondencia);
            }
        }

        // GET: Correspondencia/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
            if (correspondencia == null)
            {
                return NotFound();
            }
            return View(correspondencia);
        }

        // POST: Correspondencia/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Correspondencia correspondencia)
        {
            try
            {
                if (id != correspondencia.ID)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioCorrespondencia.ModificarAsync(correspondencia);
                    return RedirectToAction(nameof(Index));
                }
                return View(correspondencia);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la correspondencia: {ex.Message}");
                return View(correspondencia);
            }
        }

        // GET: Correspondencia/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
            if (correspondencia == null)
            {
                return NotFound();
            }
            return View(correspondencia);
        }

        // POST: Correspondencia/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioCorrespondencia.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar la correspondencia: {ex.Message}");
                return View();
            }
        }
    }
}
