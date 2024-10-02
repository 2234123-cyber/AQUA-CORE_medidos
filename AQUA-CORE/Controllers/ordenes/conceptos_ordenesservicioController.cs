using AQUA_CORE.Models.ordenes;
using AQUA_CORE.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.ordenes
{
    public class ConceptosOrdenesServicioController : Controller
    {
        private readonly ConceptosOrdenesServicioRepository _repositorioConceptos;

        public ConceptosOrdenesServicioController(ConceptosOrdenesServicioRepository repositorioConceptos)
        {
            _repositorioConceptos = repositorioConceptos;
        }

        // GET: ConceptosOrdenesServicioController
        public async Task<IActionResult> Index()
        {
            var conceptos = await _repositorioConceptos.ObtenerListadoAsync();
            return View(conceptos);
        }

        // GET: ConceptosOrdenesServicioController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var concepto = await _repositorioConceptos.ObtenerConceptoPorIdAsync(id);
            if (concepto == null)
            {
                return NotFound();
            }
            return View(concepto);
        }

        // GET: ConceptosOrdenesServicioController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ConceptosOrdenesServicioController/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(conceptos_ordenesservicio concepto)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            var nuevoId = await _repositorioConceptos.CrearAsync(concepto);
        //            if (nuevoId.HasValue)
        //            {
        //                return RedirectToAction(nameof(Index));
        //            }
        //            ModelState.AddModelError("", "Error al crear el concepto.");
        //        }
        //        return View(concepto);
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", $"Error al crear el concepto: {ex.Message}");
        //        return View(concepto);
        //    }
        //}

        // GET: ConceptosOrdenesServicioController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var concepto = await _repositorioConceptos.ObtenerConceptoPorIdAsync(id);
            if (concepto == null)
            {
                return NotFound();
            }
            return View(concepto);
        }

        // POST: ConceptosOrdenesServicioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, conceptos_ordenesservicio concepto)
        {
            try
            {
                if (id != concepto.ID)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    var resultado = await _repositorioConceptos.ModificarAsync(concepto);
                    if (resultado)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    ModelState.AddModelError("", "Error al modificar el concepto.");
                }
                return View(concepto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el concepto: {ex.Message}");
                return View(concepto);
            }
        }

        // GET: ConceptosOrdenesServicioController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var concepto = await _repositorioConceptos.ObtenerConceptoPorIdAsync(id);
            if (concepto == null)
            {
                return NotFound();
            }
            return View(concepto);
        }

        // POST: ConceptosOrdenesServicioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioConceptos.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el concepto: {ex.Message}");
                return View();
            }
        }
    }
}
