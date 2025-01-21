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
        public async Task<IActionResult> Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(C_cajas cajas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioCajas.CrearAsync(cajas);
                    return RedirectToAction(nameof(Index));
                }
                return View(cajas);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Folio: {ex.Message}");
                return View(cajas);
            }
        }

        // GET: Cajas/Edit/5
        // GET: CajasController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Console.WriteLine("ID recibido: " + id);  // Verifica el valor de id
            var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
            if (caja == null)
            {
                return NotFound();
            }
            return View(caja);
        }



        // POST: CajasController/Edit/5
        [HttpPost]
        
        public async Task<IActionResult> Edit( C_cajas elemento)
        {
          
            if (ModelState.IsValid)
            {
                await _repositorioCajas.ModificarAsync(elemento);
                return RedirectToAction(nameof(Index));
            }
            return View(elemento);
        }



        // GET: MCalle/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var c_caja = await _repositorioCajas.ObtenerDetalleAsync(id);

            if (c_caja == null)
            {
                return NotFound();
            }

            return View(c_caja);
        }


        // GET: DescuentosController/Delete/5
        public async Task<IActionResult> Deleted(int id)
		{
			var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
			if (caja == null)
			{
				return NotFound();
			}
			return View(caja);
		}

        // POST: Cajas/Delete/5
        [HttpPost, ActionName("Deleted")]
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
