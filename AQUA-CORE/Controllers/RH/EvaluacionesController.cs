
using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.RH
{
    public class EvaluacionesController : Controller
    {
        private readonly IRepositorioEvaluaciones _repositorioEvaluaciones;

        public EvaluacionesController(IRepositorioEvaluaciones repositorioEvaluaciones)
        {
            _repositorioEvaluaciones = repositorioEvaluaciones;
        }

        [HttpGet("RH/Evaluaciones/Evaluaciones")]
        public async Task<IActionResult> Evaluaciones()
        {
            var evaluaciones = await _repositorioEvaluaciones.ObtenerListado();
            return View(evaluaciones);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evaluaciones evaluacion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioEvaluaciones.CrearAsync(evaluacion);
                    return RedirectToAction(nameof(Evaluaciones));
                }
                return View(evaluacion);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Evaluación: {ex.Message}");
                return View(evaluacion);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id);
            if (evaluacion == null)
            {
                return NotFound();
            }
            return View(evaluacion);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id);
            if (evaluacion == null)
            {
                return NotFound();
            }
            return View(evaluacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioEvaluaciones.Eliminar(id);
                return RedirectToAction(nameof(Evaluaciones));
            }
            catch
            {
                return View();
            }
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id);
            if (evaluacion == null)
            {
                return NotFound();
            }
            return View(evaluacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Evaluaciones evaluacion)
        {
            try
            {
                if (id != evaluacion.id_evaluacion)
                {
                    return NotFound();
                }
                if (ModelState.IsValid)
                {
                    await _repositorioEvaluaciones.ModificarAsync(evaluacion);
                    return RedirectToAction(nameof(Evaluaciones));
                }
                return View(evaluacion);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la Evaluación: {ex.Message}");
                return View(evaluacion);
            }
        }
    }
}
