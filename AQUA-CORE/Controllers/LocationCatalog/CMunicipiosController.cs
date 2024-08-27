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
using iText.Kernel.Pdf.Canvas.Wmf;

namespace AQUA_CORE.Controllers.LocationCatalog
{
    public class CMunicipiosController : Controller
    {
        private readonly IRepositorioMunicipio _repositoriomunicipio;
        private readonly IRepositorioEstados _repositorioestados;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public CMunicipiosController(IRepositorioMunicipio RepositorioMunicipio, IRepositorioEstados repositorioEstados, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {
            this._repositoriomunicipio = RepositorioMunicipio;
            this._repositorioestados = repositorioEstados;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }


        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositoriomunicipio.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDMunicipio).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }




        public async Task<IActionResult> Create()
        {
            IEnumerable<CEstado> listado = await _repositorioestados.ObtenerListado();
            ViewBag.Estados = listado;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CMunicipio modeloMunicipio)
        {

            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositoriomunicipio.CrearAsync(modeloMunicipio);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

                ViewBag.Estados = await _repositorioestados.ObtenerListado();

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloMunicipio);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositoriomunicipio.ObtenerDetalleAsync(id);
            IEnumerable<CEstado> listado = await _repositorioestados.ObtenerListado();
            ViewBag.Estados = listado;

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CMunicipio modeloEstados)
        {
            if (id != modeloEstados.IDMunicipio)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloEstados);
            }

            await _repositoriomunicipio.ModificarAsync(modeloEstados);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositoriomunicipio.ObtenerDetalleAsync(id);
            var estados = await _repositorioestados.ObtenerDetalleAsync(rutaDetalle.C_Estado);
            ViewBag.Estados = estados.Estado;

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
                var municipioVista = await _repositoriomunicipio.ObtenerListadoV();
                var stream = await _repositoriomunicipio.GenerarCatalogoExcelAsync(municipioVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_municipio.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Municipio en Excel: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> GenerarReportePDF()
        {
            // Obtener la lista de estados desde el repositorio
            IEnumerable<CEstado> listaEstados = await _repositorioestados.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaEstados, "c_estado", "Estado")
            };

            return View(viewModel);
        }




        public async Task<IActionResult> GenerarReportePDFMunicipio()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<vista_municipio> enumerablemunicipio = await _repositoriomunicipio.ObtenerListadoV();
            List<vista_municipio> listadoMunicipio = enumerablemunicipio.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoMunicipio);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteMunicipio.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(string selectedData)
        {
            try
            {
                // Obtener el nombre completo del estado a partir de la clave
                string nombreEstado = await _repositorioestados.ObtenerNombreEstadoPorClaveAsync(selectedData);

                // se utiliza el nombre completo del estado para obtener los municipios
                IEnumerable<vista_municipio> municipiosPorEstado = await _repositoriomunicipio.ObtenerMunicipiosPorEstadoAsync(nombreEstado);

                // Verificar si se encontraron municipios
                if (!municipiosPorEstado.Any())
                {
                    throw new Exception($"No se encontraron municipios para el estado: {nombreEstado}");
                }

                // Convertir a lista
                List<vista_municipio> listadoMunicipio = municipiosPorEstado.ToList();

                // Generar el PDF con los municipios obtenidos
                byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoMunicipio);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return NotFound("No se pudo generar el reporte PDF.");
                }

                // Retornar el PDF
                return File(pdfBytes, "application/pdf", "ReporteMunicipio_" + selectedData + ".pdf");
            }
            catch (Exception ex)
            {
                // manejar la excepción, se puede registrar o retornar un mensaje
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
                return StatusCode(500, $"Ocurrió un error al procesar la solicitud: {ex.Message}");
            }
        }



        // GET: CMunicipios/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriomunicipio.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                var estados = await _repositorioestados.ObtenerDetalleAsync(sector.C_Estado);
                ViewBag.Estados = estados.Estado;

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriomunicipio.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoriomunicipio.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

    }
}
