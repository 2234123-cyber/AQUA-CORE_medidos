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
            return View(cuotasmedidas);
        }

        public async Task<IActionResult> Details(int id)
        {
            var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
            if (cuotasmedida == null)
            {
                return NotFound();
            }
            return View(cuotasmedida);
        }

        public IActionResult Create(int id)
        {
            CCuotasmedidas cuotasmedidas = new CCuotasmedidas
            {
                tarifa_id = id
            };
            return View(cuotasmedidas);
        }

        [HttpPost]
       
        public async Task<IActionResult> Create(CCuotasmedidas cuotasmedida)
        {
            
                try
                {
                    await _repositorioCuotasMedidas.CrearAsync(cuotasmedida);
                    return RedirectToAction(nameof(Index), new { id = cuotasmedida.tarifa_id });
                }
                catch (Exception ex)
                {
                    // Log the error and notify the user
                    Console.WriteLine($"Error al crear la cuota medida: {ex.Message}");
                    ModelState.AddModelError("", "Hubo un problema al guardar la cuota medida. Por favor, intente nuevamente.");
                }
       
               return RedirectToAction(nameof(Index), new { id = cuotasmedida.tarifa_id    });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
            if (cuotasmedida == null)
            {
                return NotFound();
            }
            return View(cuotasmedida);
        }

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
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    //Console.WriteLine($"Error al modificar la cuota medida: {ex.Message}");
                    //if (!await CCuotasmedidasExists(id))
                    //{
                    //    return NotFound();
                    //}
                    //else
                    //{
                    //    throw;
                    //}
                }
            }
            return View(cuotasmedida);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
            if (cuotasmedida == null)
            {
                return NotFound();
            }
            return View(cuotasmedida); // Muestra la vista de confirmación antes de eliminar
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deleteconfirm (int id)
        {
            try
            {
                var cuotasmedida = await _repositorioCuotasMedidas.ObtenerDetalleAsync(id);
                if (cuotasmedida == null)
                {
                    return NotFound(); // Si no se encuentra la cuota medida
                }

             
                await _repositorioCuotasMedidas.EliminarAsync(id);

                // Redirige al listado de cuotas después de la eliminación
                return RedirectToAction(nameof(Index), new { id = cuotasmedida.tarifa_id });
            }
            catch (Exception ex)
            {
                // En caso de error, mostrar mensaje de error
                ModelState.AddModelError("", $"Error al eliminar la cuota medida: {ex.Message}");
                return RedirectToAction(nameof(Index)); // Redirigir al listado si hay un error
            }
        }


    }
}
