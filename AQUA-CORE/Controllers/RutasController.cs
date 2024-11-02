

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
using System.Drawing;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers
{
    public class RutasController : Controller
    {

        private readonly IRepositorioRutas _repositoriorutas;
        private readonly IRepositorioRegion _repositorioregion;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;


        public RutasController(IRepositorioRutas repositorioRutas, IRepositorioRegion repositorioregion, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {

            this._repositoriorutas = repositorioRutas;
            this._repositorioregion = repositorioregion;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        [HttpGet("Rutas/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositoriorutas.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.id_ruta).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {
            IEnumerable<Regiones> listado = await _repositorioregion.ObtenerListado();
            ViewBag.Region = listado;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(Rutas modeloRutas)
        {
        
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositoriorutas.CrearAsync(modeloRutas);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                ViewBag.Region = await _repositorioregion.ObtenerListado();
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloRutas);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositoriorutas.ObtenerDetalleAsync(id);
            var region = await _repositorioregion.ObtenerDetalleAsync(ruta.id_region);
            ViewBag.region = region.Region;

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Rutas modeloRutas)
        {
          
            if (!ModelState.IsValid)
            {
                return View(modeloRutas);
            }

            var regiones = await _repositorioregion.ObtenerDetalleAsync(modeloRutas.id_region);
           

            await _repositoriorutas.ModificarAsync(modeloRutas);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositoriorutas.ObtenerDetalleAsync(id);
            var region = await _repositorioregion.ObtenerDetalleAsync(rutaDetalle.id_region);
            ViewBag.Region = region.Region;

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
                var rutasVista = await _repositoriorutas.ObtenerListadoV();
                var stream = await _repositoriorutas.GenerarCatalogoExcelAsync(rutasVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_rutas.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Rutas en Excel: {ex.Message}";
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
                var sector = await _repositoriorutas.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }
                var region = await _repositorioregion.ObtenerDetalleAsync(sector.id_region);
                ViewBag.Region = region.Region;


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
                var sector = await _repositoriorutas.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoriorutas.EliminarAsync(id);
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
            IEnumerable<Regiones> listaRegion = await _repositorioregion.ObtenerListado();


            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaRegion, "clave_region", "Region")
            };

            return View(viewModel);
        }




        public async Task<IActionResult> GenerarReportePDFRutas()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<vrutas> enumerableRuta = await _repositoriorutas.ObtenerListadoV();
            List<vrutas> listadoRuta = enumerableRuta.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoRuta);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteRutas.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(string selectedData)
        {
            try
            {
                // Obtener el nombre completo del estado a partir de la clave
                string nombreRuta = await _repositorioregion.ObtenerNombreRegionAsync(selectedData);

                // se utiliza el nombre completo del estado para obtener los municipios
                IEnumerable<vrutas> municipiosPorRegion = await _repositoriorutas.ObtenerRutaPorRegionAsync(nombreRuta);

                // Verificar si se encontraron municipios
                if (!municipiosPorRegion.Any())
                {
                    throw new Exception($"No se encontraron Rutas para la Region: {nombreRuta}");
                }

                // Convertir a lista
                List<vrutas> listadoRuta = municipiosPorRegion.ToList();

                // Generar el PDF con los municipios obtenidos
                byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoRuta);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return NotFound("No se pudo generar el reporte PDF.");
                }

                // Retornar el PDF
                return File(pdfBytes, "application/pdf", "ReporteRuta" + selectedData + ".pdf");
            }
            catch (Exception ex)
            {
                // manejar la excepción, se puede registrar o retornar un mensaje
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
                return StatusCode(500, $"Ocurrió un error al procesar la solicitud: {ex.Message}");
            }
        }

    }
}


