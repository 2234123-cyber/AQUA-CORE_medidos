using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AQUA_CORE.Controllers.CatalogServiceOrders
{
    public class MCalleController : Controller
    {
        private readonly IRepositorioMCalle _repositorioMCalle;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public MCalleController(IRepositorioMCalle repositorioMCalle, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa repositorioEmpresa)
        {
            _repositorioMCalle = repositorioMCalle;
            _datosEmpresaService = repositorioEmpresa;
            _pdfService = pdfService;
        }

        [HttpGet("MCalle/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var mcalle = await _repositorioMCalle.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedMcalle = mcalle
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(mcalle.Count() / (double)pageSize);

            return View(pagedMcalle);
        }

        // GET: MCalle/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: MCalle/Create
        [HttpPost]
        public async Task<IActionResult> Create(MCalle mCalle)
        {
            if (!ModelState.IsValid)
            {
                return View(mCalle);
            }

            //_repositorioMCalle.CrearAsync(mCalle);

            return RedirectToAction("Index");
        }

        // GET: MCalle/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioMCalle.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        // POST: MCalle/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, MCalle modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.id_materialcalle)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await _repositorioMCalle.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        // GET: MCalle/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioMCalle.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }

        // GET: MCalle/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositorioMCalle.ObtenerDetalleAsync(id);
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

        // POST: MCalle/Delete/5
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
                var sector = await _repositorioMCalle.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioMCalle.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult>GenerarReportePDFMCalle()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<MCalle> enumerableAlgoritmos = await _repositorioMCalle.ObtenerListado();
            List<MCalle> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteMaterialCalle.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var algoritmosVista = await _repositorioMCalle.ObtenerListado();
                var stream = await _repositorioMCalle.GenerarCatalogoExcelAsync(algoritmosVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_materialcalle.xlsx");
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