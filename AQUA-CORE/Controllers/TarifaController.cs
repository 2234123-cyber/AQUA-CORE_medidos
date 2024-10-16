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
    public class TarifaController : Controller
    {

        private readonly IRepositorioTarifa _repositoriotarifa;
        private readonly IRepositorioTipoUsuario _repositorioTipoUsuario;
        //private readonly IRepositorioTipoIvas _repositorioTipoIvas;

        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        //IRepositorioTipoIvas repositorioTipoIvas,
        public TarifaController(IRepositorioTarifa repositorioTarifa, IRepositorioTipoUsuario repositorioTipoUsuario, 
             IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {
            this._repositoriotarifa = repositorioTarifa;
            this._repositorioTipoUsuario = repositorioTipoUsuario;
            //this._repositorioTipoIvas = repositorioTipoIvas;
      
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        [HttpGet("Tarifa/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoConceptos = await _repositoriotarifa.ObtenerListadoV();
            


            var ElementosPag = listadoConceptos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoConceptos.OrderBy(e => e.id_tarifa).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);
        }

        public async Task<IActionResult> Crear()
        {
       
            IEnumerable<CTipoUsuario> listado = await _repositorioTipoUsuario.ObtenerListado();
            ViewBag.TipoUsuario = listado;
            

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CTarifa modelotarifa)
        {
            // Obtener los datos necesarios para la vista en caso de error
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositoriotarifa.CrearAsync(modelotarifa);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

                ViewBag.TipoUsuario = await _repositorioTipoUsuario.ObtenerListado();
               

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modelotarifa);
            }

            return RedirectToAction("Index");
        }




        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositoriotarifa.ObtenerDetalleAsync(id);
            IEnumerable<CTipoUsuario> listado = await _repositorioTipoUsuario.ObtenerListado();
           
            
            ViewBag.TipoUsuario = listado;
           
        

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CTarifa modelotarifa)
        {
            if (id != modelotarifa.id_tarifa)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modelotarifa);
            }

            await _repositoriotarifa.ModificarAsync(modelotarifa);

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositoriotarifa.ObtenerDetalleAsync(id);

            var rubro = await _repositorioTipoUsuario.ObtenerDetalleAsync(rutaDetalle.Tipo_Usuario);
            ViewBag.TipoUsuario = rubro.Descripcion;

            //var TC = await _repositorioTipoIvas.ObtenerDetalleAsync(rutaDetalle.IVA);
            //ViewBag.TipoIva = TC.Descripcion;

        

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
                var conceptoVista = await _repositoriotarifa.ObtenerListadoV();
                var stream = await _repositoriotarifa.GenerarCatalogoExcelAsync(conceptoVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_Tarifa.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Tarifa en Excel: {ex.Message}";
                return View("Error");
            }
        }




        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriotarifa.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                var rubro = await _repositorioTipoUsuario.ObtenerDetalleAsync(sector.Tipo_Usuario);
                ViewBag.TipoUsuario = rubro.Descripcion;

                //var TC = await _repositorioTipoIvas.ObtenerDetalleAsync(sector.IVA);
                //ViewBag.TipoIva = TC.Descripcion;


             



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
                var sector = await _repositoriotarifa.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoriotarifa.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }


        //public async Task<IActionResult> GenerarReportePDF()
        //{
        //    // Obtener la lista de estados desde el repositorio
        //    IEnumerable<CTipoUsuario> listaRubro = await _repositorioTipoUsuario.ObtenerListado();

        //    // Crear el modelo que será pasado a la vista
        //    var viewModel = new GenerarReportePDF
        //    {
        //        ItemsList = new SelectList(listaRubro, "id_Rubros", "Descripcion")
        //    };

        //    return View(viewModel);
        //}



        public async Task<IActionResult> GenerarReportePDFTarifas()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<VistaTarifa> enumerableTarifa = await _repositoriotarifa.ObtenerListadoV();
            List<VistaTarifa> listadoTarifas = enumerableTarifa.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoTarifas);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteTarifas.pdf");
        }


        //[HttpPost]
        //public async Task<IActionResult> GenerarReportePDFEspecifico(string selectedData)
        //{
        //    try
        //    {
        //        // Obtener el nombre completo del estado a partir de la clave
        //        string nombreConcepto = await _repositorioTipoUsuario.ObtenerConceptoPorRubroAsync(selectedData);

        //        // se utiliza el nombre completo del estado para obtener los municipios
        //        IEnumerable<vista_conceptos> municipiosPorConcepto = await _repositorioTipoUsuario.ObtenerConceptoPorRubroAsync(nombreConcepto);

        //        // Verificar si se encontraron municipios
        //        if (!municipiosPorConcepto.Any())
        //        {
        //            throw new Exception($"No se encontraron Conceptos para el Rubro: {nombreConcepto}");
        //        }

        //        // Convertir a lista
        //        List<vista_conceptos> listadoconcepto = municipiosPorConcepto.ToList();

        //        // Generar el PDF con los municipios obtenidos
        //        byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoconcepto);

        //        if (pdfBytes == null || pdfBytes.Length == 0)
        //        {
        //            return NotFound("No se pudo generar el reporte PDF.");
        //        }

        //        // Retornar el PDF
        //        return File(pdfBytes, "application/pdf", "ReporteConcepto_" + selectedData + ".pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        // manejar la excepción, se puede registrar o retornar un mensaje
        //        Console.WriteLine($"Ocurrió un error: {ex.Message}");
        //        return StatusCode(500, $"Ocurrió un error al procesar la solicitud: {ex.Message}");
        //    }
        //}

    }

}



