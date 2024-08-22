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

namespace AQUA_CORE.Controllers.ReadingsCatalog
{
    public class UbicacionMedidorController : Controller
    {
        private readonly IRepositorioUbicacionMedidor _repositorioUbicacionMedidor;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public UbicacionMedidorController(IRepositorioUbicacionMedidor RepositorioUbicacionMedidor, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {

            this._repositorioUbicacionMedidor = RepositorioUbicacionMedidor;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioUbicacionMedidor.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.id_ubiMedidor).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CUbicacionMedidor modeloUbicacionMedidor)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloUbicacionMedidor);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _repositorioUbicacionMedidor.CrearAsync(modeloUbicacionMedidor);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CUbicacionMedidor modeloUbicacionMedidor)
        {
            if (id != modeloUbicacionMedidor.id_ubiMedidor)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloUbicacionMedidor);
            }

            await _repositorioUbicacionMedidor.ModificarAsync(modeloUbicacionMedidor);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);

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
                var MedidorVista = await _repositorioUbicacionMedidor.ObtenerListado();
                var stream = await _repositorioUbicacionMedidor.GenerarCatalogoExcelAsync(MedidorVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_ubicacionmedidor.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Ubicación de Medidor en Excel: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> Eliminar(string id)
        {
            try
            {
                var sector = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);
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
                var sector = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioUbicacionMedidor.EliminarAsync(id);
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
            IEnumerable<CUbicacionMedidor> listaEstados = await _repositorioUbicacionMedidor.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaEstados, "id_ubiMedidor", "Descripcion")
            };

            return View(viewModel);
        }



        public async Task<IActionResult> GenerarReportePDFUbicacion()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<CUbicacionMedidor> enumerableEstados = await _repositorioUbicacionMedidor.ObtenerListado();
            List<CUbicacionMedidor> listadoEstados = enumerableEstados.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoEstados);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteUbicacionMedidor.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(int selectedData)
        {
            // Obtener el detalle del estado seleccionado
            var estado = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(selectedData.ToString());

            if (estado == null)
            {
                return NotFound("Ubicación Medidor seleccionado no fue encontrado.");
            }

            // Generar el reporte PDF con el estado específico
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(new List<CUbicacionMedidor> { estado });

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", $"ReporteUbicacionMedidor_{selectedData}.pdf");
        }


    }
}
