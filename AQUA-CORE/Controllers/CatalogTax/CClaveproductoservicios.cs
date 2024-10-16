using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CClaveproductoserviciosController : Controller
    {
        private readonly IRepositorioClaveproducto _repositorioClaveproducto;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;

        public CClaveproductoserviciosController(IRepositorioClaveproducto repositorioClaveproducto, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioClaveproducto = repositorioClaveproducto;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }

        // GET: CClaveproductoservicios
        [HttpGet("CClaveproductoservicios/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var productosServicios = await _repositorioClaveproducto.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedProductosServicios = productosServicios
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(productosServicios.Count() / (double)pageSize);

            return View(pagedProductosServicios);
        }

        // GET: CClaveproductoservicios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CClaveproductoservicios/Create
        [HttpPost]
        public async Task<IActionResult> Create(CClaveproductoservicio productoServicio)
        {
            if (!ModelState.IsValid)
            {
                return View(productoServicio);
            }

            await _repositorioClaveproducto.CrearAsync(productoServicio);
            return RedirectToAction("Index");
        }

        // GET: CClaveproductoservicios/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var productoServicio = await _repositorioClaveproducto.ObtenerDetalleAsync(id);
            if (productoServicio == null)
            {
                return NotFound();
            }

            return View(productoServicio);
        }

        // POST: CClaveproductoservicios/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, CClaveproductoservicio productoServicio)
        {
            if (id != productoServicio.IDProdServ)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(productoServicio);
            }

            await _repositorioClaveproducto.ModificarAsync(productoServicio);
            return RedirectToAction("Index");
        }

        // GET: CClaveproductoservicios/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var productoServicio = await _repositorioClaveproducto.ObtenerDetalleAsync(id);
            if (productoServicio == null)
            {
                return NotFound();
            }

            return View(productoServicio);
        }

        // GET: CClaveproductoservicios/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var productoServicio = await _repositorioClaveproducto.ObtenerDetalleAsync(id);
            if (productoServicio == null)
            {
                return NotFound();
            }

            return View(productoServicio);
        }

        // POST: CClaveproductoservicios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            await _repositorioClaveproducto.EliminarAsync(id.ToString());
            return RedirectToAction(nameof(Index));
        }

        // Método para generar un reporte PDF de los productos o servicios
        public async Task<IActionResult> GenerarReportePDFProductosServicios()
        {
            var productosServicios = await _repositorioClaveproducto.ObtenerListado();
            var listado = productosServicios.ToList();

            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listado);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteProductosServicios.pdf");
        }

        // Método para generar un reporte Excel del catálogo de productos o servicios
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var productosServicios = await _repositorioClaveproducto.ObtenerListado();
                var stream = await _repositorioClaveproducto.GenerarCatalogoExcelAsync(productosServicios, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_productos_servicios.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de productos/servicios en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
