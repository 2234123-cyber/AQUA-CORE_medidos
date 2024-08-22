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

namespace AQUA_CORE.Controllers
{
    public class TipoConceptoController : Controller
    {

        private readonly IRepositorioTipoConcepto repositoriotipoconcepto;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;


        public TipoConceptoController(IRepositorioTipoConcepto repositoriotipoconcepto, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {

            this.repositoriotipoconcepto = repositoriotipoconcepto;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await repositoriotipoconcepto.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.idc_tipoconcepto).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CTipoConcepto modeloTipoConcepto)
        {
           
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await repositoriotipoconcepto.CrearAsync(modeloTipoConcepto);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente.");
                return View(modeloTipoConcepto);
            }
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositoriotipoconcepto.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(string id, CTipoConcepto modeloTipoConcepto)
        {
            if (id != modeloTipoConcepto.idc_tipoconcepto)
            {
                return NotFound();
            }

            //if (!ModelState.IsValid)
            //{
            //    return View(modeloTipoConcepto);
            //}

            //await repositoriotipoconcepto.ModificarAsync(modeloTipoConcepto);

            try
            {
                await repositoriotipoconcepto.ModificarAsync(modeloTipoConcepto);
                Console.WriteLine("Datos modificados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Error al modificar el tipo de concepto: {ex.Message}");
                return View(modeloTipoConcepto);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositoriotipoconcepto.ObtenerDetalleAsync(id);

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
                var conceptoVista = await repositoriotipoconcepto.ObtenerListado();
                var stream = await repositoriotipoconcepto.GenerarCatalogoExcelAsync(conceptoVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_tipoconcepto.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo Tipo de Concepto en Excel: {ex.Message}";
                return View("Error");
            }
        }



        public async Task<IActionResult> Eliminar(string id)
        {
            try
            {
                var sector = await repositoriotipoconcepto.ObtenerDetalleAsync(id);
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
        public async Task<IActionResult> EliminarConfirmado(string id)
        {
            try
            {
                var sector = await repositoriotipoconcepto.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await repositoriotipoconcepto.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> GenerarReportePDF()
        {
            // Obtener la lista de algoritmos desde el repositorio
            IEnumerable<CTipoConcepto> listaTipoConcepto = await repositoriotipoconcepto.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaTipoConcepto, "idc_tipoconcepto", "descripicion")
            };

            return View(viewModel);
        }



        public async Task<IActionResult> GenerarReportePDFTipoConcepto()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<CTipoConcepto> enumerableTipoConcepto = await repositoriotipoconcepto.ObtenerListado();
            List<CTipoConcepto> listadoTipoConcepto = enumerableTipoConcepto.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoTipoConcepto);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteTipoConcepto.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(int selectedData)
        {
            // Obtener el detalle del estado seleccionado
            var tipoConcepto = await repositoriotipoconcepto.ObtenerDetalleAsync(selectedData.ToString());

            if (tipoConcepto == null)
            {
                return NotFound("El Tipo Concepto seleccionado no fue encontrado.");
            }

            // Generar el reporte PDF con el estado específico
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(new List<CTipoConcepto> { tipoConcepto });

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", $"ReporteTipoConcepto_{selectedData}.pdf");
        }

    }
}



