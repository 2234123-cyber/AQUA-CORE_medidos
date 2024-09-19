using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;

namespace AQUA_CORE.Controllers
{
    public class CMonedas : Controller
    {
        private readonly IRepositorioMoneda _repositorioMoneda;

        public CMonedas(IRepositorioMoneda repositorioMoneda)
        {
            _repositorioMoneda = repositorioMoneda;
        }

        // GET: CMonedas
        public async Task<IActionResult> Index()
        {
            var monedas = await _repositorioMoneda.ObtenerListadoAsync();
            return View(monedas);
        }

        // GET: CMonedas/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var moneda = await _repositorioMoneda.ObtenerDetalleAsync(id);
            if (moneda == null)
            {
                return NotFound();
            }
            return View(moneda);
        }

        // GET: CMonedas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CMonedas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CMonedum CMonedas)
        {
            if (ModelState.IsValid)
            {
                await _repositorioMoneda.CrearAsync(CMonedas);
                return RedirectToAction(nameof(Index));
            }
            return View(CMonedas);
        }

        // GET: CMonedas/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var moneda = await _repositorioMoneda.ObtenerDetalleAsync(id);
            if (moneda == null)
            {
                return NotFound();
            }
            return View(moneda);
        }

        // POST: CMonedas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CMonedum CMonedas)
        {
            if (id != CMonedas.Idmoneda)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _repositorioMoneda.ModificarAsync(CMonedas);
                }
                catch (Exception ex)
                {
                    // Manejo de errores
                    ModelState.AddModelError(string.Empty, "Error al actualizar la moneda.");
                    Console.WriteLine(ex.Message);
                }
                return RedirectToAction(nameof(Index));
            }
            return View(CMonedas);
        }

        // GET: CMonedas/Delete/5
        public async Task<IActionResult> Delete(int idmonedas)
        {
            var moneda = await _repositorioMoneda.ObtenerDetalleAsync(idmonedas);
            if (moneda == null)
            {
                return NotFound();
            }
            return View(moneda);
        }

        // POST: CMonedas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repositorioMoneda.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
