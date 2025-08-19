using AQUA_CORE.Models;
using AQUA_CORE.Servicios; 
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Almacenes
{
    public class AlmacenesController : Controller
    {
        private readonly IRepositorioAlmacenes _repositorioCAlmacenes;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService; 
        private readonly IPdfServicioCatalogo _pdfService; 

        public AlmacenesController(IRepositorioAlmacenes repositorioCAlmacenes, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioCAlmacenes = repositorioCAlmacenes;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService; 
        }

        public async Task<IActionResult> Inventario(int? page)
        {
            var almacenes = await _repositorioCAlmacenes.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedAlmacenes = almacenes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(almacenes.Count() / (double)pageSize);

            return View(pagedAlmacenes);
        }



        [HttpGet("Almacenes/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var almacenes = await _repositorioCAlmacenes.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedAlmacenes = almacenes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(almacenes.Count() / (double)pageSize);

            return View(pagedAlmacenes);
        }

        // GET: Almacenes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Almacenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CAlmacenes cAlmacen)
        {
            if (!ModelState.IsValid)
            {
                return View(cAlmacen);
            }

            try
            {
                await _repositorioCAlmacenes.CrearAsync(cAlmacen);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al crear el almacén: {ex.Message}";
                return View(cAlmacen);
            }
        }

        // GET: Almacenes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var almacen = await _repositorioCAlmacenes.ObtenerDetalleAsync(id);
            if (almacen == null)
            {
                return NotFound();
            }

            return View(almacen);
        }

        // POST: Almacenes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CAlmacenes cAlmacen)
        {
            if (id != cAlmacen.IDAlmacenes)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(cAlmacen);
            }

            try
            {
                await _repositorioCAlmacenes.ModificarAsync(cAlmacen);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar el almacén: {ex.Message}";
                return View(cAlmacen);
            }
        }

        // GET: Almacenes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var almacen = await _repositorioCAlmacenes.ObtenerDetalleAsync(id);
            if (almacen == null)
            {
                return NotFound();
            }

            return View(almacen);
        }

        // GET: Almacenes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var almacen = await _repositorioCAlmacenes.ObtenerDetalleAsync(id);
                if (almacen == null)
                {
                    return NotFound();
                }

                return View(almacen);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el almacén para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: Almacenes/Delete/5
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
                var almacen = await _repositorioCAlmacenes.ObtenerDetalleAsync(id);
                if (almacen == null)
                {
                    return NotFound();
                }

                await _repositorioCAlmacenes.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el almacén: {ex.Message}";
                return View("Error");
            }
        }

        // Método para generar reporte PDF
        public async Task<IActionResult> GenerarReportePDFAlmacenes()
        {
            IEnumerable<CAlmacenes> enumerableAlmacenes = await _repositorioCAlmacenes.ObtenerListado();
            List<CAlmacenes> listadoAlmacenes = enumerableAlmacenes.ToList();
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlmacenes.ToList());

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteAlmacenes.pdf");
        }

        // Método para imprimir catálogo en Excel
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var almacenesVista = await _repositorioCAlmacenes.ObtenerListado();
                var stream = await _repositorioCAlmacenes.GenerarCatalogoExcelAsync(almacenesVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_almacenes.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Almacenes en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
