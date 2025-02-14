using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;
using iText.Kernel.Pdf;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Controllers.ordenes
{

    public class AlcantarilladoController : Controller
    {


        private readonly IRepositorioAlcantarillado _repositorioAlcantarillado;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public AlcantarilladoController(IRepositorioAlcantarillado RepositorioAlcantarillado, IPdfServicioCatalogo Repositoriocatalogo, IRespositorioDatosEmpresa reporteempresa)
        {
            _repositorioAlcantarillado = RepositorioAlcantarillado;
            _pdfService = Repositoriocatalogo;
            _datosEmpresaService = reporteempresa;
        }

      
        // GET: CuotasFijaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        // GET: DescuentosController
        [HttpGet("Alcantarillado/Index/{id}/{tipoServicio}")]
       


        public async Task<IActionResult> Index(int id, string tipoServicio)
        {
            ViewBag.IdTarifa = id;
            ViewBag.Tipo = tipoServicio;

            var tarifa = await _repositorioAlcantarillado.ObtenerListadoAsync(id, tipoServicio);
            if (tarifa == null)
            {
                return NotFound();
            }


            return View(tarifa);
        }


        // GET: DescuentosController/Edit/5
       

        
        public async Task<IActionResult> Deleted(int id)
        {
            var tar = await _repositorioAlcantarillado.ObtenerDetalleAsync(id);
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
                await _repositorioAlcantarillado.EliminarAsync(ccuotas.Id);
                return RedirectToAction("Index", new { id = ccuotas.tarifaId, tipoServicio = ccuotas.tipo_servicio });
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
                await _repositorioAlcantarillado.CrearAsync(cuotaFija);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(cuotaFija);
            }
            return RedirectToAction("Index", new { id = cuotaFija.tarifaId, tipoServicio = cuotaFija.tipo_servicio });
        }




        [HttpGet("CuotasPorceAlcantarillado/{id}")]
        public async Task<IActionResult> CuotasPorceAlcantarillado(int id, string tipoServicio)
        {
            List<Porcentajes> listado = (List<Porcentajes>)await _repositorioAlcantarillado.ObtenerListadoporcentajeAsync(id, tipoServicio);
            ViewBag.idtarifa = id;
            ViewBag.tipo_Servicio = tipoServicio;
            return View(listado);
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
      
        public async Task<IActionResult> Createporcentaje(Porcentajes cuotaFija)
        {



            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioAlcantarillado.porcentajeCuota(cuotaFija);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(cuotaFija);
            }
            return RedirectToAction("CuotasPorceAlcantarillado","Alcantarillado", new { id = cuotaFija.tarifa_id, tipoServicio = cuotaFija.tipo_servicio });
        }


        public async Task<IActionResult> GenerarReportePDF(int id, string tipoServicio)
        {



            IEnumerable<CCuotaFija> Fija = await _repositorioAlcantarillado.ObtenerListadoAsync(id, tipoServicio);
            List<CCuotaFija> listadoCuota = Fija?.ToList() ?? new List<CCuotaFija>();



            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoCuota);
            if (listadoCuota == null || !listadoCuota.Any())
            {
                return NotFound("No se encontraron cuotas para generar el reporte.");
            }


            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteCuotasFija.pdf");
        }

        public async Task<IActionResult> GenerarReporteporcentajesPDF(int id, string tipoServicio)
        {



            IEnumerable<Porcentajes> Fija = await _repositorioAlcantarillado.ObtenerListadoporcentajeAsync(id, tipoServicio);
            List<Porcentajes> listadoCuota = Fija?.ToList() ?? new List<Porcentajes>();



            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoCuota);
            if (listadoCuota == null || !listadoCuota.Any())
            {
                return NotFound("No se encontraron cuotas para generar el reporte.");
            }


            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteCuotasFija.pdf");
        }

        public async Task<IActionResult> Deleted1(int id, string tarifa)
        {
            var tar = await _repositorioAlcantarillado.ObtenerDetalleporcentajesAsync(id);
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
                await _repositorioAlcantarillado.EliminarporcentajeAsync(ccuotas.id);
                return RedirectToAction("CuotasPorceAlcantarillado", "Alcantarillado", new { id = ccuotas.tarifa_id, tipoServicio = ccuotas.tipo_servicio });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar la cuota fija: {ex.Message}");
                return View(ccuotas);
            }
        }


    }
}



