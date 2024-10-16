using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Almacenistas
{
    public class AlmacenistasController : Controller
    {
        private readonly IRepositorioAlmacenistas _repositorioAlmacenistas;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public AlmacenistasController(IRepositorioAlmacenistas repositorioAlmacenistas, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioAlmacenistas = repositorioAlmacenistas;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }
        [HttpGet("CAlmacenistas/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var almacenistas = await _repositorioAlmacenistas.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedAlmacenistas = almacenistas
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(almacenistas.Count() / (double)pageSize);

            return View(pagedAlmacenistas);
        }

        // GET: Almacenistas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Almacenistas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CAlmacenistas cAlmacenista)
        {
            if (!ModelState.IsValid)
            {
                return View(cAlmacenista);
            }

            try
            {
                await _repositorioAlmacenistas.CrearAsync(cAlmacenista);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al crear el almacenista: {ex.Message}";
                return View(cAlmacenista);
            }
        }

        // GET: Almacenistas/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var almacenista = await _repositorioAlmacenistas.ObtenerDetalleAsync(id);
            if (almacenista == null)
            {
                return NotFound();
            }

            return View(almacenista);
        }

        // POST: Almacenistas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CAlmacenistas cAlmacenista)
        {
            if (id != cAlmacenista.IDAlmacenista)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(cAlmacenista);
            }

            try
            {
                await _repositorioAlmacenistas.ModificarAsync(cAlmacenista);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar el almacenista: {ex.Message}";
                return View(cAlmacenista);
            }
        }

        // GET: Almacenistas/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var almacenista = await _repositorioAlmacenistas.ObtenerDetalleAsync(id);
            if (almacenista == null)
            {
                return NotFound();
            }

            return View(almacenista);
        }

        // GET: Almacenistas/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var almacenista = await _repositorioAlmacenistas.ObtenerDetalleAsync(id);
                if (almacenista == null)
                {
                    return NotFound();
                }

                return View(almacenista);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el almacenista para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: Almacenistas/Delete/5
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
                var almacenista = await _repositorioAlmacenistas.ObtenerDetalleAsync(id);
                if (almacenista == null)
                {
                    return NotFound();
                }

                await _repositorioAlmacenistas.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el almacenista: {ex.Message}";
                return View("Error");
            }
        }

        // Método para generar reporte PDF
        public async Task<IActionResult> GenerarReportePDFAlmacenistas()
        {
            IEnumerable<CAlmacenistas> listadoAlmacenistas = await _repositorioAlmacenistas.ObtenerListado();
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlmacenistas.ToList());

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteAlmacenistas.pdf");
        }

        // Método para imprimir catálogo en Excel
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var almacenistasVista = await _repositorioAlmacenistas.ObtenerListado();
                var stream = await _repositorioAlmacenistas.GenerarCatalogoExcelAsync(almacenistasVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_almacenistas.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Almacenistas en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
