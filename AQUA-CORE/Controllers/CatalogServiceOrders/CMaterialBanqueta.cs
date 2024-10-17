using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AQUA_CORE.Controllers.CatalogServiceOrders
{
    public class CMaterialBanqueta : Controller
    {
        private readonly IRepositorioBanqueta _RepositorioMBanqueta;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public CMaterialBanqueta(IRepositorioBanqueta RepositorioMBanqueta, IRespositorioDatosEmpresa repositorioEmpresa, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _RepositorioMBanqueta = RepositorioMBanqueta;
            _pdfService = pdfService;
            _datosEmpresaService = repositorioEmpresa;

        }

        [HttpGet("CMaterialBanqueta/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var mbanqueta = await _RepositorioMBanqueta.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedMbanqueta = mbanqueta
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(mbanqueta.Count() / (double)pageSize);

            return View(pagedMbanqueta);
        }

        // GET: CMaterialBanqueta/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: CMaterialBanqueta/Create
        [HttpPost]
        public async Task<IActionResult> Create(MBanqueta MBanqueta)
        {
            if (!ModelState.IsValid)
            {
                return View(MBanqueta);
            }

            await _RepositorioMBanqueta.CrearAsync(MBanqueta);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var materialBanqueta = await _RepositorioMBanqueta.ObtenerDetalleAsync(id);

            if (materialBanqueta == null)
            {
                return NotFound();
            }

            return View(materialBanqueta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MBanqueta modeloBanqueta)
        {
            if (id != modeloBanqueta.id_materialbanqueta)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloBanqueta);
            }

            await _RepositorioMBanqueta.ModificarAsync(modeloBanqueta);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var materialBanquetaDetalle = await _RepositorioMBanqueta.ObtenerDetalleAsync(id);

            if (materialBanquetaDetalle == null)
            {
                return NotFound();
            }

            return View(materialBanquetaDetalle);
        }

        // GET: CMaterialBanqueta/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var materialBanqueta = await _RepositorioMBanqueta.ObtenerDetalleAsync(id);
                if (materialBanqueta == null)
                {
                    return NotFound();
                }

                return View(materialBanqueta);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el material para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: CMaterialBanqueta/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var materialBanqueta = await _RepositorioMBanqueta.ObtenerDetalleAsync(id);
                if (materialBanqueta == null)
                {
                    return NotFound();
                }

                await _RepositorioMBanqueta.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el material: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> GenerarReportePDFMaterialBanqueta()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<MBanqueta> enumerableAlgoritmos = await _RepositorioMBanqueta.ObtenerListado();
            List<MBanqueta> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteMaterialBanqueta.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var algoritmosVista = await _RepositorioMBanqueta.ObtenerListado();
                var stream = await _RepositorioMBanqueta.GenerarCatalogoExcelAsync(algoritmosVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_materialbanqueta.xlsx");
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
