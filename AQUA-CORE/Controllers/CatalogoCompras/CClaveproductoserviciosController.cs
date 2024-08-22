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
    public class CClaveproductoservicios : Controller
    {

        private readonly IRepositorioClaveproducto _repositorioclaveproducto;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;


        public CClaveproductoservicios(IRepositorioClaveproducto repositorioClaveproducto, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {
            this._repositorioclaveproducto = repositorioClaveproducto;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioclaveproducto.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDProdServ).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CClaveproductoservicio modeloClaveproducto)
        {
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioclaveproducto.CrearAsync(modeloClaveproducto);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloClaveproducto);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioclaveproducto.ObtenerDetalleAsync(id);
           
            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CClaveproductoservicio modeloClaveproducto)
        {
            if (id != modeloClaveproducto.IDProdServ)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloClaveproducto);
            }

            await _repositorioclaveproducto.ModificarAsync(modeloClaveproducto);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioclaveproducto.ObtenerDetalleAsync(id);
            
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
                var productoVista = await _repositorioclaveproducto.ObtenerListado();
                var stream = await _repositorioclaveproducto.GenerarCatalogoExcelAsync(productoVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_ClaveProducto.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Clave Producto en Excel: {ex.Message}";
                return View("Error");
            }
        }



        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositorioclaveproducto.ObtenerDetalleAsync(id);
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
        public async Task<IActionResult> ConfirmarEliminacion(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositorioclaveproducto.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioclaveproducto.EliminarAsync(id);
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
            IEnumerable<CClaveproductoservicio> listaproducto = await _repositorioclaveproducto.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaproducto, "IDProdServ", "ClaveProdServ")
            };

            return View(viewModel);
        }



        public async Task<IActionResult> GenerarReportePDFClaveProductoServicio()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<CClaveproductoservicio> enumerableproducto = await _repositorioclaveproducto.ObtenerListado();
            List<CClaveproductoservicio> listadoProducto = enumerableproducto.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoProducto);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteProducto.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(int selectedData)
        {
            // Obtener el detalle del estado seleccionado
            var producto = await _repositorioclaveproducto.ObtenerDetalleAsync(selectedData.ToString());

            if (producto == null)
            {
                return NotFound("La clave producto servicio seleccionado no fue encontrado.");
            }

            // Generar el reporte PDF con el estado específico
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(new List<CClaveproductoservicio> { producto });

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", $"ReporteProductoServicio_{selectedData}.pdf");
        }



    }
}


