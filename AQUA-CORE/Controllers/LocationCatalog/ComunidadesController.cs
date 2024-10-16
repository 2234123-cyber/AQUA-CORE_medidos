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
    public class ComunidadesController : Controller
    {

        private readonly IRepositorioComunidades repositoriocomunidades;
        private readonly IRepositorioMunicipio repositoriomunicipio;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public ComunidadesController(IRepositorioComunidades repositorioComunidades, IRepositorioMunicipio repositorioMunicipio, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {
            this.repositoriocomunidades = repositorioComunidades;
            this.repositoriomunicipio = repositorioMunicipio;
            this._datosEmpresaService = datosEmpresaService;
            this._pdfService = pdfService;
        }

        [HttpGet("Comunidades/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await repositoriocomunidades.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.id_comunidad).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {
            IEnumerable<CMunicipio> listado = await repositoriomunicipio.ObtenerListado();
            ViewBag.Municipios = listado;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CComunidades modeloComunidades)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(modeloComunidades);
            //}

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/

            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await repositoriocomunidades.CrearAsync(modeloComunidades);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

                ViewBag.Municipios = await repositoriomunicipio.ObtenerListado();

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloComunidades);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositoriocomunidades.ObtenerDetalleAsync(id);
            IEnumerable<CMunicipio> listado = await repositoriomunicipio.ObtenerListado();
            ViewBag.Municipios = listado;

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CComunidades modeloComunidades)
        {
            if (id != modeloComunidades.id_comunidad)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloComunidades);
            }

            await repositoriocomunidades.ModificarAsync(modeloComunidades);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositoriocomunidades.ObtenerDetalleAsync(id);
            var municipio = await repositoriomunicipio.ObtenerDetalleAsync(rutaDetalle.id_municipio);
            ViewBag.Municipio = municipio.Descripcion;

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
                var comunidadesVista = await repositoriocomunidades.ObtenerListadoV();
                var stream = await repositoriocomunidades.GenerarCatalogoExcelAsync(comunidadesVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_comunidades.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de comunidades en Excel: {ex.Message}";
                return View("Error");
            }
        }




        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await repositoriocomunidades.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                var municipio = await repositoriomunicipio.ObtenerDetalleAsync(sector.id_municipio);
                ViewBag.Municipio = municipio.Descripcion;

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
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await repositoriocomunidades.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await repositoriocomunidades.EliminarAsync(id);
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
            // Obtener la lista de estados desde el repositorio
            IEnumerable<CMunicipio> listaMunicipio = await repositoriomunicipio.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaMunicipio, "C_Municipio", "Descripcion")
            };

            return View(viewModel);
        }


        public async Task<IActionResult> GenerarReportePDFComunidad()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<VComunidades> enumerableComunidad = await repositoriocomunidades.ObtenerListadoV();
            List<VComunidades> listadoComunidad = enumerableComunidad.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoComunidad);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteComunidad.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(string selectedData)
        {
            try
            {
                // Obtener el nombre completo del municipio a partir de la clave
                string nombreMunicipio = await repositoriomunicipio.ObtenerNombreMunicipioPorClaveAsync(selectedData);

                // Usar el nombre completo para buscar las comunidades
                IEnumerable<VComunidades> comunidadesPorMunicipio = await repositoriocomunidades.ObtenerComunidadPorMunicipioAsync(nombreMunicipio);

                // Verificar si se encontraron municipios
                if (!comunidadesPorMunicipio.Any())
                {
                    throw new Exception($"No se encontraron Comunidades para el Municipio: {selectedData}");
                }

                // Convertir a lista
                List<VComunidades> listadoComunidades = comunidadesPorMunicipio.ToList();

                // Generar el PDF con las comunidades obtenidas
                byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoComunidades);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return NotFound("No se pudo generar el reporte PDF.");
                }

                // Retornar el PDF
                return File(pdfBytes, "application/pdf", "ReporteComunidad_" + selectedData + ".pdf");
            }
            catch (Exception ex)
            {
                // manejar la excepción
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
                return StatusCode(500, $"Ocurrió un error al procesar la solicitud: {ex.Message}");
            }
        }


    }
}


