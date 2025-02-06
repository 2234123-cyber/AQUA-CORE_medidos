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
            var listadoConceptos = await _repositoriotarifa.ObtenerListadoVAsync();
            


            var ElementosPag = listadoConceptos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoConceptos.Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);
        }

        public async Task<IActionResult> Crear()
        {
            CTarifa tarifa = new CTarifa();
            try
            {
                IEnumerable<CTipoUsuario> listado = await _repositorioTipoUsuario.ObtenerListado();

                if (listado == null || !listado.Any())
                {
                    ModelState.AddModelError(string.Empty, "No hay tipos de usuario disponibles.");
                }

                ViewBag.TipoUsuario = listado;

                return View(tarifa);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de tipos de usuario: {ex.Message}");
                return RedirectToAction("Error", "Home"); // Asegúrate de tener un método de manejo de errores
            }
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CTarifa modelotarifa)
        {
            // Obtener los datos necesarios para la vista en caso de error
            try
            {
                if (modelotarifa.ModoCobroAlcantarilladoId == null)
                {
                    modelotarifa.ModoCobroAlcantarilladoId = 0;
                }

                if (modelotarifa.ModoCobroAlcantarilladoId == null)
                {
                    modelotarifa.ModoCobroAlcantarilladoId = 0;
                }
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




        public async Task<IActionResult> Editar(int id)
        {
            IEnumerable<CTipoUsuario> listado = await _repositorioTipoUsuario.ObtenerListado();

            if (listado == null || !listado.Any())
            {
                ModelState.AddModelError(string.Empty, "No hay tipos de usuario disponibles.");
            }

            ViewBag.TipoUsuario = listado;
            CTarifa tarifa = await _repositoriotarifa.ObtenerDetalleAsync(id);
            return View(tarifa);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CTarifa modelotarifa)
        {
            IEnumerable<CTipoUsuario> listado = await _repositorioTipoUsuario.ObtenerListado();

            if (listado == null || !listado.Any())
            {
                ModelState.AddModelError(string.Empty, "No hay tipos de usuario disponibles.");
            }

            ViewBag.TipoUsuario = listado;

            await _repositoriotarifa.ModificarAsync(modelotarifa);

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Detalles(int id)
        {
            IEnumerable<CTipoUsuario> listado = await _repositorioTipoUsuario.ObtenerListado();

            if (listado == null || !listado.Any())
            {
                ModelState.AddModelError(string.Empty, "No hay tipos de usuario disponibles.");
            }

            ViewBag.TipoUsuario = listado;
            VTarifa tarifa = await _repositoriotarifa.ObtenerDetalleVAsync(id);
            return View(tarifa);
        }




        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            return RedirectToAction("Index");
        }




        public async Task<IActionResult> Eliminar(string id)
        {
            return RedirectToAction("Index");
        }
          


        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(string id)
        {
            return RedirectToAction("Index");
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
            IEnumerable<VTarifa> enumerableTarifa = await _repositoriotarifa.ObtenerListadoVAsync();
            List<VTarifa> listadoTarifas = enumerableTarifa.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoTarifas);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteTarifas.pdf");
        }



    }

}



