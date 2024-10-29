using AQUA_CORE.Models;
using AQUA_CORE.Models.ordenes;
using AQUA_CORE.servicios.ordenes;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.ordenes
{
    public class c_estadosordenesController : Controller
    {
        private readonly IRepositorioc_estadosordenes _repositorioc_estadosordenes;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public c_estadosordenesController(IRepositorioc_estadosordenes repositorioc_estadosordenes, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioc_estadosordenes = repositorioc_estadosordenes;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }


        [HttpGet("c_estadosordenes/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var estadosOrdenes = await _repositorioc_estadosordenes.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedestadosOrdenes = estadosOrdenes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(estadosOrdenes.Count() / (double)pageSize);

            return View(pagedestadosOrdenes);
        }

        // GET: Almacenes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Almacenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(C_estadosordenes modeloC_estadosordenes)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloC_estadosordenes);
            }

            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioc_estadosordenes.CrearAsync(modeloC_estadosordenes);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                ViewBag.DIRECCION = await _repositorioc_estadosordenes.ObtenerListado();
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloC_estadosordenes);
            }
            return RedirectToAction("Index");
        }

        // GET:direcciones/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var ordenes = await _repositorioc_estadosordenes.ObtenerDetalleAsync(id);
            if (ordenes == null)
            {
                return NotFound();
            }

            return View(ordenes);
        }

        // POST: Almacenes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, C_estadosordenes modeloC_estadosordenes)
        {
            if (id != modeloC_estadosordenes.IDEstadosordenes)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloC_estadosordenes);
            }

            try
            {
                await _repositorioc_estadosordenes.ModificarAsync(modeloC_estadosordenes);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar la c_estadosordenes {ex.Message}";
                return View(modeloC_estadosordenes);
            }
        }

        // GET: Almacenes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ORDENES = await _repositorioc_estadosordenes.ObtenerDetalleAsync(id);
            if (ORDENES == null)
            {
                return NotFound();
            }

            return View(ORDENES);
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
                var ORDENES = await _repositorioc_estadosordenes.ObtenerDetalleAsync(id);
                if (ORDENES == null)
                {
                    return NotFound();
                }

                await _repositorioc_estadosordenes.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar la estados ordenes para eliminación: {ex.Message}";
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
                var ORDENES = await _repositorioc_estadosordenes.ObtenerDetalleAsync(id);
                if (ORDENES == null)
                {
                    return NotFound();
                }

                await _repositorioc_estadosordenes.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el estado ordenes: {ex.Message}";
                return View("Error");
            }
        }

        // Método para generar reporte PDF
        public async Task<IActionResult> GenerarReportePDFDirecciones()
        {
            // Obtener el listado desde el repositorio de forma asíncrona

            IEnumerable<C_estadosordenes> enumerableestadisordenes = await _repositorioc_estadosordenes.ObtenerListado();
            List<C_estadosordenes> listado = enumerableestadisordenes.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listado.ToList());

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "Reportec_estadosordenes.pdf");
        }

        // Método para imprimir catálogo en Excel
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var direccionesvista = await _repositorioc_estadosordenes.ObtenerListado();
                var stream = await _repositorioc_estadosordenes.GenerarCatalogoExcelAsync(direccionesvista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_direcciones.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Direcciones en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
