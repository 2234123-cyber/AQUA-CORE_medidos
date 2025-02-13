using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;

namespace AQUA_CORE.Controllers.ordenes
{
    public class CuotasSaneamientoController : Controller
    {


        private readonly IRepositorioCuotasSaneamiento _repositorioCuotasSaneamiento;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public CuotasSaneamientoController(IRepositorioCuotasSaneamiento RepositorioCuotasSaneamiento, IPdfServicioCatalogo Repositoriocatalogo, IRespositorioDatosEmpresa reporteempresa)
        {
            _repositorioCuotasSaneamiento = RepositorioCuotasSaneamiento;
            _pdfService = Repositoriocatalogo;
            _datosEmpresaService = reporteempresa;
        }

        // GET: DescuentosController
        [HttpGet("Alcantarillado/Index")]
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
        public async Task<IActionResult> Saneamiento(int id, string tipoServicio)
        {
            ViewBag.IdTarifa = id;
            ViewBag.Tipo = tipoServicio;

            var tarifa = await _repositorioCuotasSaneamiento.ObtenerListadoAsync(id, tipoServicio);
            if (tarifa == null)
            {
                return NotFound();
            }


            return View(tarifa);
        }

       
        public async Task<IActionResult> Deleted(int id)
        {
            var tar = await _repositorioCuotasSaneamiento.ObtenerDetalleAsync(id);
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
                await _repositorioCuotasSaneamiento.EliminarAsync(ccuotas.Id);
                return RedirectToAction("Saneamiento", new { id = ccuotas.tarifaId, tipoServicio = ccuotas.tipo_servicio });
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
                await _repositorioCuotasSaneamiento.CrearAsync(cuotaFija);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(cuotaFija);
            }
            return RedirectToAction("saneamiento", new { id = cuotaFija.tarifaId, tipoServicio = cuotaFija.tipo_servicio });
        }


        public async Task<IActionResult> Deleted1(int id, string tarifa)
        {
            var tar = await _repositorioCuotasSaneamiento.ObtenerListadoporcentajeAsync(id, tarifa);
            if (tar == null)
            {
                return NotFound();
            }
            return View(tar);
        }

        // POST: DescuentosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deleted1(Porcentajes ccuotas)
        {
            try
            {
                await _repositorioCuotasSaneamiento.EliminarporcentajeAsync(ccuotas.id);
                return RedirectToAction("CuotasPorceSaneamiento", new { id = ccuotas.tarifa_id, tipoServicio = ccuotas.tipo_servicio });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar la cuota fija: {ex.Message}");
                return View(ccuotas);
            }
        }

        [HttpGet]
        public IActionResult Createporcentaje(int id, string tipo_servicio)
        {
            Porcentajes cuotaFija = new Porcentajes();
            cuotaFija.tarifa_id = id;
            cuotaFija.tipo_servicio = tipo_servicio;

            return View(cuotaFija);
        }

        // POST: Almacenes/Create
        [HttpPost]

        public async Task<IActionResult> Createporcentaje(Porcentajes Saneamiento)
        {



            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioCuotasSaneamiento.porcentajesaneamiento(Saneamiento);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(Saneamiento);
            }
            return RedirectToAction("CuotasPorceSaneamiento", "CuotasSaneamiento", new { id = Saneamiento.tarifa_id, tipoServicio = Saneamiento.tipo_servicio });
        }

        [HttpGet("CuotasPorceAlcantarillado/{id}")]
        public async Task<IActionResult> CuotasPorceSaneamiento(int id, string tipoServicio)
        {
            List<Porcentajes> listado = (List<Porcentajes>)await _repositorioCuotasSaneamiento.ObtenerListadoporcentajeAsync(id, tipoServicio);
            ViewBag.idtarifa = id;
            ViewBag.tipo_Servicio = tipoServicio;
            return View(listado);
        }

    }
}



