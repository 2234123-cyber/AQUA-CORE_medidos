using AQUA_CORE.Models;
using AQUA_CORE.Repositories;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class FormasServicioController : Controller
    {
        private readonly IRepositorioFormaServicio _repositorioFormaServicio;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public FormasServicioController(IRepositorioFormaServicio repositorioFormaServicio, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioFormaServicio = repositorioFormaServicio;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioFormaServicio.ObtenerListadoAsync();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDFormaservicio).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Create()
        {

            return View();
        }

        

        // POST: FormasServicio/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FormaServicio formaServicio)
        {
            if (!ModelState.IsValid)
            {
                return View(formaServicio);
            }

            try
            {
                await _repositorioFormaServicio.CrearAsync(formaServicio);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al crear la forma de servicio: {ex.Message}";
                return View(formaServicio);
            }
        }

        // GET: FormasServicio/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var formaServicio = await _repositorioFormaServicio.ObtenerDetalleAsync(id);
            if (formaServicio == null)
            {
                return NotFound();
            }

            return View(formaServicio);
        }

        // POST: FormasServicio/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FormaServicio formaServicio)
        {
            if (id != formaServicio.IDFormaservicio)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(formaServicio);
            }

            try
            {
                await _repositorioFormaServicio.ModificarAsync(formaServicio);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar la forma de servicio: {ex.Message}";
                return View(formaServicio);
            }
        }

        // GET: FormasServicio/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var formaServicio = await _repositorioFormaServicio.ObtenerDetalleAsync(id);
            if (formaServicio == null)
            {
                return NotFound();
            }

            return View(formaServicio);
        }

        // GET: FormasServicio/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var formaServicio = await _repositorioFormaServicio.ObtenerDetalleAsync(id);
                if (formaServicio == null)
                {
                    return NotFound();
                }

                return View(formaServicio);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar la forma de servicio para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: FormasServicio/Delete/5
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
                var formaServicio = await _repositorioFormaServicio.ObtenerDetalleAsync(id);
                if (formaServicio == null)
                {
                    return NotFound();
                }

                await _repositorioFormaServicio.EliminarAsync(id); // Asumiendo que tienes un método EliminarAsync en el repositorio
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar la forma de servicio: {ex.Message}";
                return View("Error");
            }
        }

        // Método para generar reporte PDF
        public async Task<IActionResult> GenerarReportePDFFormaservicio()
        {
            IEnumerable<FormaServicio> listadoFormasServicio = await _repositorioFormaServicio.ObtenerListadoAsync();
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoFormasServicio.ToList());

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteFormasServicio.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var solicitudes = await _repositorioFormaServicio.ObtenerListadoAsync();
                var stream = await _repositorioFormaServicio.GenerarCatalogoExcelAsync(solicitudes, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_solicitudes.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Solicitudes en Excel: {ex.Message}";
                return View("Error");
            }
        }

    }
}
