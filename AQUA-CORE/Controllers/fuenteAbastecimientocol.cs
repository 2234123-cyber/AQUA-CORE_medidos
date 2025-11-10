using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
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

        // GET: /fuenteAbastecimiento/Index
        [HttpGet]
        public async Task<IActionResult> Index(string? searchString, int page = 1, int pageSize = 10)
        {
            var listadoFuentes = (await _repositoriofuenteAbastecimiento.ObtenerListado()).ToList();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var s = searchString.Trim().ToLower();
                listadoFuentes = listadoFuentes.Where(f =>
                    (f.nombre ?? string.Empty).ToLower().Contains(s) ||
                    (f.concesion ?? string.Empty).ToLower().Contains(s) ||
                    (f.Estatus ?? string.Empty).ToLower().Contains(s)).ToList();
            }

            // Paginación
            int count = listadoFuentes.Count;
            var elementosPag = listadoFuentes
                .OrderBy(f => f.nombre)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.SearchString = searchString;

            return View(elementosPag);
        }

        // GET: /fuenteAbastecimiento/crear
        [HttpGet]
        public IActionResult crear()
        {
            // Puedes precargar defaults si quieres:
            // return View(new fuenteAbastecimiento { fechacreacion = DateTime.Today, Estatus = "Activo" });
            return View();
        }

        // POST: /fuenteAbastecimiento/crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> crear(fuenteAbastecimiento fuente)
        {
            if (!ModelState.IsValid)
                return View(fuente);

            try
            {
                await _repositoriofuenteAbastecimiento.CrearAsync(fuente);
                TempData["Ok"] = "Fuente creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al crear la fuente de abastecimiento: {ex.Message}";
                return View(fuente);
            }
        }

        // GET: /fuenteAbastecimiento/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return NotFound();

            // Usa el overload por int (evita problemas de tipos)
            var fuente = await _repositoriofuenteAbastecimiento.ObtenerDetalleAsynci(id);
            if (fuente == null)
                return NotFound();

            return View(fuente);
        }

        // POST: /fuenteAbastecimiento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, fuenteAbastecimiento fuente)
        {
            if (id != fuente.id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(fuente);

            try
            {
                await _repositoriofuenteAbastecimiento.ModificarAsync(fuente);
                TempData["Ok"] = "Fuente actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar la fuente de abastecimiento: {ex.Message}";
                return View(fuente);
            }
        }

        // GET: /fuenteAbastecimiento/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return NotFound();

            var fuente = await _repositoriofuenteAbastecimiento.ObtenerDetalleAsynci(id);
            if (fuente == null)
                return NotFound();

            return View(fuente);
        }

        // GET: /fuenteAbastecimiento/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return NotFound();

            var fuente = await _repositoriofuenteAbastecimiento.ObtenerDetalleAsynci(id);
            if (fuente == null)
                return NotFound();

            return View(fuente);
        }

        // POST: /fuenteAbastecimiento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id <= 0)
                return NotFound();

            try
            {
                await _repositoriofuenteAbastecimiento.EliminarAsync(id);
                TempData["Ok"] = "Fuente eliminada.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar la fuente de abastecimiento: {ex.Message}";
                return View("Error");
            }
        }

        // GET: /fuenteAbastecimiento/GenerarReportePDF
        public async Task<IActionResult> GenerarReportePDF()
        {
            var listadoFuentes = (await _repositoriofuenteAbastecimiento.ObtenerListado()).ToList();
            var pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoFuentes);

            if (pdfBytes == null || pdfBytes.Length == 0)
                return NotFound("No se pudo generar el reporte PDF.");

            return File(pdfBytes, "application/pdf", "ReporteFuentesAbastecimiento.pdf");
        }

        // GET: /fuenteAbastecimiento/ImprimirCatalogoExcel
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var fuentes = await _repositoriofuenteAbastecimiento.ObtenerListado();
                var bytes = await _repositoriofuenteAbastecimiento.GenerarCatalogoExcelAsync(fuentes, datosEmpresa.NombreEmpresa);

                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_fuentes_abastecimiento.xlsx");
            }
            catch (NotImplementedException)
            {
                TempData["Error"] = "La exportación a Excel aún no está implementada.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de fuentes de abastecimiento en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
