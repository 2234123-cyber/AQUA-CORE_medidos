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
    public class CTipoUsuariosController : Controller
    {

        private readonly IRepositorioTipoUsuario _repositoriotipousuario;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public CTipoUsuariosController(IRepositorioTipoUsuario repositorioTipoUsuario, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {

            this._repositoriotipousuario = repositorioTipoUsuario;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositoriotipousuario.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.id).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Create()
        {
         
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CTipoUsuario modelotipousuario)
        {
          
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositoriotipousuario.CrearAsync(modelotipousuario);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

              
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modelotipousuario);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositoriotipousuario.ObtenerDetalleAsync(id);
           

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CTipoUsuario modeloTipoUsuario)
        {
            if (id != modeloTipoUsuario.id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloTipoUsuario);
            }

            await _repositoriotipousuario.ModificarAsync(modeloTipoUsuario);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositoriotipousuario.ObtenerDetalleAsync(id);
     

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
                var tipousuarioVista = await _repositoriotipousuario.ObtenerListado();
                var stream = await _repositoriotipousuario.GenerarCatalogoExcelAsync(tipousuarioVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_TipoUsuarios.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Tipo de Usuario en Excel: {ex.Message}";
                return View("Error");
            }
        }




        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriotipousuario.ObtenerDetalleAsync(id);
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
                var sector = await _repositoriotipousuario.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoriotipousuario.EliminarAsync(id);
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
            IEnumerable<CTipoUsuario> listaTipoUsuario = await _repositoriotipousuario.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaTipoUsuario, "id", "Descripcion")
            };

            return View(viewModel);
        }



        public async Task<IActionResult> GenerarReportePDFTipoUsuario()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<CTipoUsuario> enumerableTipoUsuario = await _repositoriotipousuario.ObtenerListado();
            List<CTipoUsuario> listadoTipoUsuario = enumerableTipoUsuario.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoTipoUsuario);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteTipoUsuario.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(int selectedData)
        {
            // Obtener el detalle del estado seleccionado
            var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync(selectedData);

            if (tipousuario == null)
            {
                return NotFound("El Tipo Usuario seleccionado no fue encontrado.");
            }

            // Generar el reporte PDF con el estado específico
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(new List<CTipoUsuario> { tipousuario });

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", $"ReporteTipoUsuario_{selectedData}.pdf");
        }
    }
}


