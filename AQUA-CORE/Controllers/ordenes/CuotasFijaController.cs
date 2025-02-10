using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.ordenes;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.ordenes
{
    public class CuotasFijaController : Controller
    {


        private readonly IRepositorioCuotasFijas _repositorioCuotasFijas;

        public CuotasFijaController(IRepositorioCuotasFijas RepositorioCuotasFijas)
        {
            _repositorioCuotasFijas = RepositorioCuotasFijas;
        }

        // GET: DescuentosController
        [HttpGet("CuotaFija/Index")]
        // GET: CuotasFijaController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CuotasFijaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

      
        // GET: DescuentosController/Edit/5
        public async Task<IActionResult> TarifaCuota(int id, string tipoServicio)
        {
           
            var tarifa = await _repositorioCuotasFijas.ObtenerListadoAsync(id,tipoServicio);
            if (tarifa == null)
            {
                return NotFound();
            }
            return View(tarifa);
        }

        // POST: DescuentosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TarifaCuota(int id, CCuotaFija Cuotas)
        {
            try
            {
                if (id != Cuotas.tarifaId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioCuotasFijas.ModificarAsync(Cuotas);
                    return RedirectToAction(nameof(Index));
                }
                return View(Cuotas);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la tarifa: {ex.Message}");
                return View(Cuotas);
            }
        }

        // GET: Almacenes/Delete/5
        public async Task<IActionResult> Deleted(int id)
        {
            var tar = await _repositorioCuotasFijas.ObtenerDetalleAsync(id);
            if (tar == null)
            {
                return NotFound();
            }
            return View(tar);
        }

        // POST: DescuentosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deleted(int id, CCuotaFija ccuotas)
        {
            try
            {
                await _repositorioCuotasFijas.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el descuento: {ex.Message}");
                return View(ccuotas);
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        // POST: Almacenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CCuotaFija cuotaFija)
        {
            if (!ModelState.IsValid)
            {
                return View(cuotaFija);
            }

            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioCuotasFijas.CrearAsync(cuotaFija);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(cuotaFija);
            }
            return RedirectToAction("Index");
        }
    }
}
