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
using System.Reflection;
using System.Text.RegularExpressions;

namespace AQUA_CORE.Controllers
{
    public class CGiroesController : Controller
    {

        private readonly IRepositorioGiro _repositoriogiro;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;


        public CGiroesController(IRepositorioGiro repositorioGiro, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {

            this._repositoriogiro = repositorioGiro;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositoriogiro.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDCodGir).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Create()
        {
           
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CGiro modeloGiro)
        {
            ValidateUpperCase(modeloGiro);

            // Verificar si el campo codgir ya existe en la base de datos
            var existeGiro = await _repositoriogiro.VerificarExistenciaAsync(modeloGiro.codgir);

            if (existeGiro != null)
            {
                // Si el código ya existe, agregar un error al ModelState y regresa a la vista con el modelo actual
                ModelState.AddModelError("codgir", "Ya existe un giro con este código. Por favor, ingrese un código diferente.");
                return View(modeloGiro);
            }

            if (!ModelState.IsValid)
            {
                return View(modeloGiro);
            }

            try
            {

                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositoriogiro.CrearAsync(modeloGiro);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloGiro);
            }
            return RedirectToAction("Index");
        }


        private void ValidateUpperCase(CGiro modeloGiro)
        {
            // Obtener todas las propiedades públicas del modelo
            var properties = typeof(CGiro).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                // Validar solo propiedades de tipo string
                if (property.PropertyType == typeof(string))
                {
                    string value = property.GetValue(modeloGiro) as string;

                    if (!string.IsNullOrEmpty(value) && !Regex.IsMatch(value, @"^[A-Z]+$"))
                    {
                        ModelState.AddModelError(property.Name, $"El campo {property.Name} debe contener solo letras mayúsculas.");
                    }
                }
            }

        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositoriogiro.ObtenerDetalleAsync(id);       

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CGiro modeloGiro)
        {
            if (id != modeloGiro.IDCodGir)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloGiro);
            }

            await _repositoriogiro.ModificarAsync(modeloGiro);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositoriogiro.ObtenerDetalleAsync(id);
          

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
                var giroVista = await _repositoriogiro.ObtenerListado();
                var stream = await _repositoriogiro.GenerarCatalogoExcelAsync(giroVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_giro.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Giro en Excel: {ex.Message}";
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
                var sector = await _repositoriogiro.ObtenerDetalleAsync(id);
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
                var sector = await _repositoriogiro.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoriogiro.EliminarAsync(id);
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
            IEnumerable<CGiro> listaGiro = await _repositoriogiro.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaGiro, "IDCodGir", "codgir")
            };

            return View(viewModel);
        }



        public async Task<IActionResult> GenerarReportePDFGiro()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<CGiro> enumerableGiro = await _repositoriogiro.ObtenerListado();
            List<CGiro> listadoGiro = enumerableGiro.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoGiro);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteGiro.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(int selectedData)
        {
            // Obtener el detalle del estado seleccionado
            var giro = await _repositoriogiro.ObtenerDetalleAsync(selectedData);

            if (giro == null)
            {
                return NotFound("El Giro seleccionado no fue encontrado.");
            }

            // Generar el reporte PDF con el estado específico
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(new List<CGiro> { giro });

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", $"ReporteGiro_{selectedData}.pdf");
        }
    }
}


