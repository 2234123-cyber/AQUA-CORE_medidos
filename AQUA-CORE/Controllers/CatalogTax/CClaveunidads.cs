using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CClaveunidadsController : Controller
    {
        private readonly IRepositorioClaveunidad _repositorioClaveunidad;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;

        public CClaveunidadsController(IRepositorioClaveunidad repositorioClaveunidad, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioClaveunidad = repositorioClaveunidad;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }

        // GET: CClaveunidads

        [HttpGet("CClaveunidads/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var unidades = await _repositorioClaveunidad.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedUnidades = unidades
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(unidades.Count() / (double)pageSize);

            return View(pagedUnidades);
        }

        // GET: CClaveunidads/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CClaveunidads/Create
        [HttpPost]
        public async Task<IActionResult> Create(CClaveunidad unidad)
        {
            if (!ModelState.IsValid)
            {
                return View(unidad);
            }

            await _repositorioClaveunidad.CrearAsync(unidad);
            return RedirectToAction("Index");
        }

        // GET: CClaveunidads/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var unidad = await _repositorioClaveunidad.ObtenerDetalleAsync(id);
            if (unidad == null)
            {
                return NotFound();
            }

            return View(unidad);
        }

        // POST: CClaveunidads/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, CClaveunidad unidad)
        {
            if (id != unidad.IDClaveUnidad)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(unidad);
            }

            await _repositorioClaveunidad.ModificarAsync(unidad);
            return RedirectToAction("Index");
        }

        // GET: CClaveunidads/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var unidad = await _repositorioClaveunidad.ObtenerDetalleAsync(id);
            if (unidad == null)
            {
                return NotFound();
            }

            return View(unidad);
        }

        // GET: CClaveunidads/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var unidad = await _repositorioClaveunidad.ObtenerDetalleAsync(id);
            if (unidad == null)
            {
                return NotFound();
            }

            return View(unidad);
        }

        // POST: CClaveunidads/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            await _repositorioClaveunidad.EliminarAsync(id.ToString());
            return RedirectToAction(nameof(Index));
        }

        // Método para generar un reporte PDF de las unidades
        public async Task<IActionResult> GenerarReportePDFUnidades()
        {
            var unidades = await _repositorioClaveunidad.ObtenerListado();
            var listado = unidades.ToList();

            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listado);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteUnidades.pdf");
        }

        // Método para generar un reporte Excel del catálogo de unidades
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var unidades = await _repositorioClaveunidad.ObtenerListado();
                var stream = await _repositorioClaveunidad.GenerarCatalogoExcelAsync(unidades, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_unidades.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de unidades en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
