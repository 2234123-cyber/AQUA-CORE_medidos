using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class CCuotasmedidasController : Controller
    {
        private readonly IRepositorioCuotasMedidas _repositorioCuotasMedidas;

        public CCuotasmedidasController(IRepositorioCuotasMedidas repositorioCuotasMedidas)
        {
            _repositorioCuotasMedidas = repositorioCuotasMedidas;
        }


        public async Task<IActionResult> Index(int id)
        {
            var cuotasmedidas = await _repositorioCuotasMedidas.ObtenerListadoAsync(id);
            ViewBag.TarifaId = id;
            Console.WriteLine($"Número de cuotas medidas obtenidas: {cuotasmedidas.Count()}");

            return View(cuotasmedidas);
        }

        public async Task<IActionResult> Details(int id)
        {
            // Obtener detalles de una cuota medida utilizando solo el id
            var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
            if (cuotasmedida == null)
            {
                return NotFound();
            }
            return View(cuotasmedida);
        }

        // GET: CCuotasmedidas/Create
        public IActionResult Create(int id)
        {
            CCuotasmedidas cuotasmedidas = new CCuotasmedidas();
            cuotasmedidas.tarifa_id = id;
            return View(cuotasmedidas);
        }

        // POST: CCuotasmedidas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CCuotasmedidas cuotasmedida)
        {
            if (ModelState.IsValid)
            {
                await _repositorioCuotasMedidas.CrearAsync(cuotasmedida);
                return RedirectToAction(nameof(Index), new {id= cuotasmedida.tarifa_id});
            }
            return View(cuotasmedida);
        }

        // GET: CCuotasmedidas/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
            if (cuotasmedida == null)
            {
                return NotFound();
            }
            return View(cuotasmedida);
        }

        // POST: CCuotasmedidas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CCuotasmedidas cuotasmedida)
        {
            if (id != cuotasmedida.id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _repositorioCuotasMedidas.ModificarAsync(cuotasmedida);
                }
                catch (Exception)
                {
                    if (!await CCuotasmedidasExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cuotasmedida);
        }

        // GET: CCuotasmedidas/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
            if (cuotasmedida == null)
            {
                return NotFound();
            }
            return View(cuotasmedida);
        }

        // POST: CCuotasmedidas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repositorioCuotasMedidas.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CCuotasmedidasExists(int id)
        {
            var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
            return cuotasmedida != null;
        }
    }
}
