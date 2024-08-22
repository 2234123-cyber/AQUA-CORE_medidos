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
    public class RolesController : Controller
    {
        private readonly IRepositorioRoles _repositorioRoles;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public RolesController(IRepositorioRoles RepositorioRoles, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {
            this._repositorioRoles = RepositorioRoles;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioRoles.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.id).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CRoles modeloRoles)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloRoles);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            await _repositorioRoles.CrearAsync(modeloRoles);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioRoles.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CRoles modeloRoles)
        {
            if (id != modeloRoles.id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloRoles);
            }

            await _repositorioRoles.ModificarAsync(modeloRoles);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioRoles.ObtenerDetalleAsync(id);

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
                var rolesVista = await _repositorioRoles.ObtenerListado();
                var stream = await _repositorioRoles.GenerarCatalogoExcelAsync(rolesVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_TipoRoles.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo Tipo de Roles en Excel: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var sector = await _repositorioRoles.ObtenerDetalleAsync(id);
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
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            try
            {
                var sector = await _repositorioRoles.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioRoles.EliminarAsync(id);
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
            IEnumerable<CRoles> listaRoles = await _repositorioRoles.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaRoles, "id", "nombre")
            };

            return View(viewModel);
        }



        public async Task<IActionResult> GenerarReportePDFRoles()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<CRoles> enumerableRoles = await _repositorioRoles.ObtenerListado();
            List<CRoles> listadoRoles = enumerableRoles.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoRoles);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteRoles.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(int selectedData)
        {
            // Obtener el detalle del estado seleccionado
            var roles = await _repositorioRoles.ObtenerDetalleAsync(selectedData);

            if (roles == null)
            {
                return NotFound("El Rol seleccionado no fue encontrado.");
            }

            // Generar el reporte PDF con el estado específico
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(new List<CRoles> { roles });

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", $"ReporteRoles_{selectedData}.pdf");
        }

    }
}
