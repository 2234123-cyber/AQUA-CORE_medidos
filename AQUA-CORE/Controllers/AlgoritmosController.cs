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
using System.Linq;  // Asegúrate de tener esto importado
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
using iText.Commons.Actions.Contexts;

namespace AQUA_CORE.Controllers
{
    public class AlgoritmosController : Controller
    {
        private readonly IRepositorioAlgoritmos repositorioalgoritmos;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioEstadoToma _repositorioEstadoToma;

        public AlgoritmosController(IRepositorioAlgoritmos repositorioAlgoritmos, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService, IRepositorioEstadoToma repositorioEstadosToma)
        {
            this.repositorioalgoritmos = repositorioAlgoritmos;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositorioEstadoToma = repositorioEstadosToma;
        }

        [HttpGet("Algoritmos/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoRegion = await repositorioalgoritmos.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);

            int count = listadoRegion.OrderBy(e => e.Clave).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);
        }

        public async Task<IActionResult> Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Algoritmos modeloAlgoritmos)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmos);
            }

            //await repositorioalgoritmos.CrearAsync(modeloAlgoritmos);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(string id)
        {
            try
            {
            
                var algoritmo = await repositorioalgoritmos.ObtenerDetalleAsync(id);

                if (algoritmo == null)
                {
                    return NotFound();
                }

              
                var estadosToma = (await _repositorioEstadoToma.ObtenerListado()).ToList();

          
                if (estadosToma == null || !estadosToma.Any())
                {
                    ViewBag.EstadosToma = new List<SelectListItem>(); 
                }
                else
                {
       
                    ViewBag.EstadosToma = estadosToma.Select(e => new SelectListItem
                    {
                        Text = e.Descripcion,
                        Value = e.Clave.ToString() 
                    }).ToList();
                }

                return View(algoritmo);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cargar el algoritmo: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Algoritmos modeloAlgoritmos)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmos); 
            }

            try
            {
               
                var estado = await _repositorioEstadoToma.ObtenerDetalleAsync(modeloAlgoritmos.cambiarestadoa);

           
                if (estado == null)
                {
                    ViewBag.ErrorMessage = "Estado no encontrado";
                    return View(modeloAlgoritmos);
                }

              
                await repositorioalgoritmos.ModificarAsync(modeloAlgoritmos);
                return RedirectToAction("Index"); 
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al actualizar el algoritmo: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositorioalgoritmos.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }

        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await repositorioalgoritmos.ObtenerDetalleAsync(id);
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
        public async Task<IActionResult> ConfirmarEliminacion(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await repositorioalgoritmos.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await repositorioalgoritmos.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> GenerarReportePDFAlgoritmos()
        {
            IEnumerable<Algoritmos> enumerableAlgoritmos = await repositorioalgoritmos.ObtenerListado();
            List<Algoritmos> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "ReporteAlgoritmos.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var algoritmosVista = await repositorioalgoritmos.ObtenerListado();
                var stream = await repositorioalgoritmos.GenerarCatalogoExcelAsync(algoritmosVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_algoritmos.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Algoritmos en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}
