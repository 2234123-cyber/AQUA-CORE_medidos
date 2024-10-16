using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AQUA_CORE.Controllers
{
    public class CMonedas : Controller
    {
        private readonly IRepositorioMoneda _repositorioMoneda;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public CMonedas(IRepositorioMoneda repositorioMoneda, IPdfServicioCatalogo pdfService)
        {
            _repositorioMoneda = repositorioMoneda;
            _pdfService = pdfService;
        }

        // GET: CMonedas

        [HttpGet("CMonedas/Index")]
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
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositorioMoneda.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositorioMoneda.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioMoneda.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> GenerarReportePDFMonedas()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<CMonedum> enumerableAlgoritmos = await _repositorioMoneda.ObtenerListadoAsync();
            List<CMonedum> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteMonedas.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var algoritmosVista = await _repositorioMoneda.ObtenerListadoAsync();
                var stream = await _repositorioMoneda.GenerarCatalogoExcelAsync(algoritmosVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_moneda.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Monedas en Excel: {ex.Message}";
                return View("Error");
            }
        }


    }
}
