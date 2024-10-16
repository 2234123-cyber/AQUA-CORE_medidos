using AQUA_CORE.Models.caja;
using AQUA_CORE.Controllers;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.caja
{
    public class c_descuentosController : Controller
    {
        private readonly IRepositorioc_descuentos _repositorioDescuentos;

        public c_descuentosController(IRepositorioc_descuentos repositorioDescuentos)
        {
            _repositorioDescuentos = repositorioDescuentos;
        }

        // GET: DescuentosController
        [HttpGet("c_descuentos/Index")]
        public async Task<IActionResult> Index()
        {
            var descuentos = await _repositorioDescuentos.ObtenerListado();
            return View(descuentos);
        }

        // GET: DescuentosController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var descuento = await _repositorioDescuentos.ObtenerDetalleAsync(id);
            if (descuento == null)
            {
                return NotFound();
            }
            return View(descuento);
        }

        // GET: DescuentosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DescuentosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(c_descuentos descuento)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioDescuentos.CrearAsync(descuento);
                    return RedirectToAction(nameof(Index));
                }
                return View(descuento);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el descuento: {ex.Message}");
                return View(descuento);
            }
        }

        // GET: DescuentosController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var descuento = await _repositorioDescuentos.ObtenerDetalleAsync(id);
            if (descuento == null)
            {
                return NotFound();
            }
            return View(descuento);
        }

        // POST: DescuentosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, c_descuentos descuento)
        {
            try
            {
                if (id != descuento.idDescuento)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioDescuentos.ModificarAsync(descuento);
                    return RedirectToAction(nameof(Index));
                }
                return View(descuento);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el descuento: {ex.Message}");
                return View(descuento);
            }
        }

        // GET: DescuentosController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var descuento = await _repositorioDescuentos.ObtenerDetalleAsync(id);
            if (descuento == null)
            {
                return NotFound();
            }
            return View(descuento);
        }

        // POST: DescuentosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioDescuentos.EliminarAsync(id);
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
