using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AQUA_CORE.Controllers.CatalogServiceOrders
{
    public class CMaterialToma : Controller

    {

        private readonly IRepositorioToma _RepositorioMToma;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public CMaterialToma(IRepositorioToma RepositorioMToma, IRespositorioDatosEmpresa repositorioEmpresa, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _RepositorioMToma = RepositorioMToma;
            _pdfService = pdfService;
            _datosEmpresaService = repositorioEmpresa;

        }

        [HttpGet("CMaterialToma/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var mtoma = await _RepositorioMToma.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedmtoma = mtoma
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(mtoma.Count() / (double)pageSize);

            return View(pagedmtoma);
        }

        // GET: CPaises/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DescuentosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MToma toma)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _RepositorioMToma.CrearAsync(toma);
                    return RedirectToAction(nameof(Index));
                }
                return View(toma);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la toma: {ex.Message}");
                return View(toma);
            }
        }
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _RepositorioMToma.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MToma modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.id_materialtoma)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await _RepositorioMToma.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _RepositorioMToma.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }


        // GET: CPaises/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _RepositorioMToma.ObtenerDetalleAsync(id);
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

        // POST: CPaises/Delete/5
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
                var sector = await _RepositorioMToma.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _RepositorioMToma.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> GenerarReportePDFMaterialToma()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<MToma> enumerableAlgoritmos = await _RepositorioMToma.ObtenerListado();
            List<MToma> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteMaterialToma.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var algoritmosVista = await _RepositorioMToma.ObtenerListado();
                var stream = await _RepositorioMToma.GenerarCatalogoExcelAsync(algoritmosVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_materialtoma.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Material Toma en Excel: {ex.Message}";
                return View("Error");
            }
        }

    }
}
