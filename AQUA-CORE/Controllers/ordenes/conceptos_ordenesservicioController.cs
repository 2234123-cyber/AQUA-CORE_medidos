using AQUA_CORE.Models.caja;
using AQUA_CORE.Controllers;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Models.ordenes;

namespace AQUA_CORE.Controllers.ordenes
{
    public class conceptos_ordenesserviciocontroller : Controller
    {
        private readonly IRepositorioConceptos_ordenesservicio _repositorioConceptos;
        private readonly IRepositorioDepartamentos _repositorioDepartamentos;
       

        public conceptos_ordenesserviciocontroller(IRepositorioConceptos_ordenesservicio repositorioConceptos, IRepositorioDepartamentos repositorioDepartamentos)
        {
            _repositorioConceptos = repositorioConceptos;
            _repositorioDepartamentos = repositorioDepartamentos;
        }

        // GET: DescuentosController
        [HttpGet("Conceptos_ordenesservicio/Index")]
        public async Task<IActionResult> Index(string? searchstring)
        {
            ViewBag.searchstring = searchstring;
            if (searchstring == null)
            {
              var  conceptos = await _repositorioConceptos.ObtenerListado();
                return View(conceptos);
            }
            else
            {
               var conceptos = await _repositorioConceptos.ObtenerListadoxconcepto(searchstring);
                return View(conceptos);
            }

            
        }

        // GET: DescuentosController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var concepto = await _repositorioConceptos.ObtenerDetalleAsync(id);
            if (concepto == null)
            {
                return NotFound();
            }
            return View(concepto);
        }

        // GET: DescuentosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DescuentosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(conceptos_ordenesservicio concepto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioConceptos.CrearAsync(concepto);
                    return RedirectToAction(nameof(Index));
                }
                return View(concepto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el descuento: {ex.Message}");
                return View(concepto);
            }
        }

        // GET: DescuentosController/Edit/5
        public async Task<IActionResult> Edit(int ID)
        {
            var descuento = await _repositorioConceptos.ObtenerDetalleAsync(ID);
            if (descuento == null)
            {
                return NotFound();
            }
            return View(descuento);
        }

        // POST: DescuentosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int ID, conceptos_ordenesservicio concepto)
        {
            try
            {
                if (ID != concepto.ID)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioConceptos.ModificarAsync(concepto);
                    return RedirectToAction(nameof(Index));
                }
                return View(concepto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el descuento: {ex.Message}");
                return View(concepto);
            }
        }

        // GET: DescuentosController/Delete/5
        public async Task<IActionResult> Delete(int ID)
        {
            var concepto = await _repositorioConceptos.ObtenerDetalleAsync(ID);
            if (concepto == null)
            {
                return NotFound();
            }
            return View(concepto);
        }

        // POST: DescuentosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int ID, IFormCollection collection)
        {
            try
            {
                await _repositorioConceptos.EliminarAsync(ID);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el descuento: {ex.Message}");
                return View();
            }
        }
    }
}
