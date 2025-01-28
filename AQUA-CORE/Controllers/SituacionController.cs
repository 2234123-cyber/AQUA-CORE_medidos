using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Document = iText.Layout.Document;
using Table = iText.Layout.Element.Table;
using Cell = iText.Layout.Element.Cell;
using Border = iText.Layout.Borders.Border;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Image = iText.Layout.Element.Image;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models.caja;
using AQUA_CORE.ViewsModels;

namespace AQUA_CORE.Controllers
{
    public class SituacionController : Controller
    {
        private readonly IRepositorioSituacion _repositoriosituacion;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioAlgoritmos _repositorioalgoritmos;
        private readonly ILogger<SituacionController> _logger;


        public SituacionController(IRepositorioSituacion repositorioSituacion, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService, IRepositorioAlgoritmos repositorioalgoritmos, ILogger<SituacionController> logger)
        {
            this._repositoriosituacion = repositorioSituacion;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositorioalgoritmos = repositorioalgoritmos;
            _logger = logger;
        }

        [HttpGet("Situacion/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoRegion = await _repositoriosituacion.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);

            // Paginación
            int count = listadoRegion.OrderBy(e => e.Clave).Count(); // Total number of elements
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);
        }

        // Acción GET de Crear
        // Acción GET de Crear
        public async Task<IActionResult> Crear()
        {
            try
            {
                // Obtenemos la lista de algoritmos disponibles
                var algoritmos = (await _repositorioalgoritmos.ObtenerListado()).ToList();

                // Si no hay algoritmos, mostramos un mensaje vacío en el dropdown
                ViewBag.Algoritmos = algoritmos?.Any() ?? false
                    ? algoritmos.Select(e => new SelectListItem
                    {
                       
                        Value= e.clave.ToString(),
                        Text = e.Descrip  // Solo mostramos la descripción del algoritmo
                           
                    }).ToList()
                    : new List<SelectListItem>();

                return View();
            }
            catch (Exception ex)
            {
                // En caso de error, mostramos un mensaje en la vista
                ViewBag.ErrorMessage = $"Error al cargar los algoritmos: {ex.Message}";
                return View("Error");
            }
        }

        // Acción POST de Crear
        [HttpPost]
        public async Task<IActionResult> Crear(CSituacion modeloSituacion)
        {
          

            try
            {
                // Lógica para crear el modelo en la base de datos
                await _repositoriosituacion.CrearAsync(modeloSituacion);
               
                _logger.LogInformation("Datos insertados correctamente");

                // Redirigimos a la vista principal (Index) luego de la creación
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // En caso de error, mostramos un mensaje en la vista
                _logger.LogError(ex, "Error al insertar datos en Crear");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Error: {ex.Message}");
                return View(modeloSituacion);
            }
        }





        public async Task<IActionResult> Editar(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }
            var algoritmos = (await _repositorioalgoritmos.ObtenerListado()).ToList();

            // Si no hay algoritmos, mostramos un mensaje vacío en el dropdown
            ViewBag.Algoritmos = algoritmos?.Any() ?? false
                ? algoritmos.Select(e => new SelectListItem
                {

                    Value = e.clave.ToString(),
                    Text = e.Descrip  // Solo mostramos la descripción del algoritmo

                }).ToList()
                : new List<SelectListItem>();

            var ruta = await _repositoriosituacion.ObtenerDetalleAsync(id);
            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

 
        [HttpPost]
        public async Task<IActionResult> Editar(CSituacion elementoer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _repositoriosituacion.ModificarAsync(elementoer);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar los datos.");
                    Console.WriteLine($"Error al actualizar datos: {ex.Message}");
                    return View(elementoer);
                }
            }
            return View(elementoer);
        }


        public async Task<IActionResult> Detalles(int id)
        {
            if (id <= 0)  // Verificación mejorada para id no válido
            {
                return NotFound();
            }

            var rutaDetalle = await _repositoriosituacion.ObtenerDetalleV(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var comunidadesVista = await _repositoriosituacion.ObtenerListado();
                var stream = await _repositoriosituacion.GenerarCatalogoExcelAsync(comunidadesVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_situacion.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Situación en Excel: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            if (id <= 0)  // Verificación mejorada para id no válido
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriosituacion.ObtenerDetalleAsync(id);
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

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id <= 0)  // Verificación mejorada para id no válido
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriosituacion.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoriosituacion.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> GenerarReportePDFSituacion()
        {
            IEnumerable<VsituacionAlgoritmo> enumerableSituacion = await _repositoriosituacion.ObtenerListadoV();
            List<VsituacionAlgoritmo> listadoSituacion = enumerableSituacion.ToList();

            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoSituacion);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteSituacion.pdf");
        }
    }
}
