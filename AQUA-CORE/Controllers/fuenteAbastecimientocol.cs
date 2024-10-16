using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class fuenteAbastecimientoController : Controller
    {
        private readonly IRepositoriofuenteAbastecimiento _repositoriofuenteAbastecimiento;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public fuenteAbastecimientoController(
            IRepositoriofuenteAbastecimiento repositoriofuenteAbastecimiento,
            IPdfServicioCatalogo pdfService,
            IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositoriofuenteAbastecimiento = repositoriofuenteAbastecimiento;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }

        [HttpGet("fuenteAbastecimiento/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoFuentes = await _repositoriofuenteAbastecimiento.ObtenerListado();

            var elementosPag = listadoFuentes.Skip((page - 1) * pageSize).Take(pageSize);

            // Paginación
            int count = listadoFuentes.Count();
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(elementosPag);
        }

        public async Task<IActionResult> crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> crear(fuenteAbastecimiento fuente) 
        {
           
           
            try
            {
                await _repositoriofuenteAbastecimiento.CrearAsync(fuente);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al crear la fuente de abastecimiento: {ex.Message}";
                return View(fuente);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0) 
            {
                return NotFound();
            }

            var fuente = await _repositoriofuenteAbastecimiento.ObtenerDetalleAsync(id.ToString());
            if (fuente == null)
            {
                return NotFound();
            }

            return View(fuente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, fuenteAbastecimiento fuente) //
        {
            if (id != fuente.id) 
            {
                return NotFound();
            }

            try
            {
                await _repositoriofuenteAbastecimiento.ModificarAsync(fuente);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar la fuente de abastecimiento: {ex.Message}";
                return View(fuente);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0) // Cambiado de == 0 a <= 0
            {
                return NotFound();
            }

            var fuente = await _repositoriofuenteAbastecimiento.ObtenerDetalleAsync(id.ToString());
            if (fuente == null)
            {
                return NotFound();
            }

            return View(fuente);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) 
            {
                return NotFound();
            }

            try
            {
                var fuente = await _repositoriofuenteAbastecimiento.ObtenerDetalleAsync(id.ToString());
                if (fuente == null)
                {
                    return NotFound();
                }

                return View(fuente);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar la fuente de abastecimiento para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id <= 0) 
            {
                return NotFound();
            }

            try
            {
                await _repositoriofuenteAbastecimiento.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar la fuente de abastecimiento: {ex.Message}";
                return View("Error");
            }
        }

        // Método para generar reporte PDF (ejemplo)
        public async Task<IActionResult> GenerarReportePDF()
        {
            IEnumerable<fuenteAbastecimiento> listadoFuentes = await _repositoriofuenteAbastecimiento.ObtenerListado();
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoFuentes.ToList());

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteFuentesAbastecimiento.pdf");
        }

        // Método para imprimir catálogo en Excel (ejemplo)
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var fuentes = await _repositoriofuenteAbastecimiento.ObtenerListado();
                var stream = await _repositoriofuenteAbastecimiento.GenerarCatalogoExcelAsync(fuentes, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_fuentes_abastecimiento.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de fuentes de abastecimiento en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
