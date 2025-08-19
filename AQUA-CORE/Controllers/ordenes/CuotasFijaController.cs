using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;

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
        public async Task<IActionResult> TarifaCuota(int id, string tipoServicio, string TipoUsuario)
        {
            ViewBag.IdTarifa = id;
            ViewBag.Tipo = tipoServicio;
            ViewBag.TipoUsuario = TipoUsuario;

            var tarifa = await _repositorioCuotasFijas.ObtenerListadoAsync(id, tipoServicio);
            if (tarifa == null)
            {
                return NotFound();
            }
            
           
            return View(tarifa);
        }

        //// POST: DescuentosController/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> TarifaCuota(int id, CCuotaFija Cuotas)
        //{
        //    try
        //    {
        //        if (id != Cuotas.tarifaId)
        //        {
        //            return NotFound();
        //        }

        //        if (ModelState.IsValid)
        //        {
        //            await _repositorioCuotasFijas.ModificarAsync(Cuotas);
        //            return RedirectToAction(nameof(Index));
        //        }
        //        return View(Cuotas);
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", $"Error al editar la tarifa: {ex.Message}");
        //        return View(Cuotas);
        //    }
        //}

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
        public async Task<IActionResult> Deleted(CCuotaFija ccuotas)
        {
            try
            {
                await _repositorioCuotasFijas.EliminarAsync(ccuotas.Id);
                return RedirectToAction("TarifaCuota", new { id = ccuotas.tarifaId, tipoServicio = ccuotas.tipo_servicio });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar la cuota fija: {ex.Message}");
                return View(ccuotas);
            }
        }

        public IActionResult Create(int id, string tipo_servicio)
        {
            CCuotaFija cuotaFija = new CCuotaFija();
            cuotaFija.tarifaId = id;
            cuotaFija.tipo_servicio = tipo_servicio;
            
            return View(cuotaFija);
        }

        // POST: Almacenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CCuotaFija cuotaFija)
        {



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
            return RedirectToAction("TarifaCuota", new { id = cuotaFija.tarifaId, tipoServicio = cuotaFija.tipo_servicio });
        }
    }
}
