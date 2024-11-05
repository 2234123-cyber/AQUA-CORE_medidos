using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class CajasController : Controller
    {
        private readonly IRepositorioC_cajas _repositorioCajas;

        public CajasController(IRepositorioC_cajas repositorioCajas)
        {
            _repositorioCajas = repositorioCajas;
        }

        // GET: Cajas/Index
        public async Task<IActionResult> Index(int? page)
        {
            var cajas = await _repositorioCajas.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedCajas = cajas
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(cajas.Count() / (double)pageSize);

            return View(pagedCajas);
        }

        // GET: Cajas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cajas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(C_cajas modeloCaja)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloCaja);
            }

            try
            {
                await _repositorioCajas.CrearAsync(modeloCaja);
                Console.WriteLine("Caja creada correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear caja: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloCaja);
            }

            return RedirectToAction("Index");
        }

        // GET: Cajas/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
            if (caja == null)
            {
                return NotFound();
            }

            return View(caja);
        }

        // POST: Cajas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, C_cajas modeloCaja)
        {
            if (id != modeloCaja.IDCajas)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloCaja);
            }

            try
            {
                await _repositorioCajas.ModificarAsync(modeloCaja);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar la caja: {ex.Message}";
                return View(modeloCaja);
            }
        }

        // GET: Cajas/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
            if (caja == null)
            {
                return NotFound();
            }

            return View(caja);
        }

        // GET: Cajas/Delete/5
        public async Task<IActionResult> Deleted(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
                if (caja == null)
                {
                    return NotFound();
                }

                await _repositorioCajas.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar la caja para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: Cajas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
                if (caja == null)
                {
                    return NotFound();
                }

                await _repositorioCajas.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar la caja: {ex.Message}";
                return View("Error");
            }
        }
    }
}
