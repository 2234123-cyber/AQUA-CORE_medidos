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


        public ComunidadesController(IRepositorioComunidades repositorioComunidades, IRepositorioMunicipio repositorioMunicipio)
        {

            this.repositoriocomunidades = repositorioComunidades;
            this.repositoriomunicipio = repositorioMunicipio;

        }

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

        public async Task<IActionResult> Editar(string id)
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

        public async Task<IActionResult> Detalles(string id)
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
                var listadoAlgoritmos = await repositoriocomunidades.ObtenerListado();
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoAlgoritmos");

                    // Establecer el título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Algoritmos";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Establecer la fecha
                    worksheet.Cells["A2:E2"].Merge = true;
                    worksheet.Cells["A2"].Value = date1;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:E3"].Merge = true;
                    worksheet.Cells["A3"].Value = "COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO";
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "Clave";
                    worksheet.Cells[5, 2].Value = "Descripción";
                    worksheet.Cells[5, 3].Value = "Acción";
                    worksheet.Cells[5, 4].Value = "Número de Meses";
                    worksheet.Cells[5, 5].Value = "Cambiar Estado";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:E5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Rellenar la hoja de trabajo con los datos de los algoritmos
                    int row = 6;
                    foreach (var algoritmo in listadoAlgoritmos)
                    {
                        worksheet.Cells[row, 1].Value = algoritmo.id_comunidad;
                        worksheet.Cells[row, 2].Value = algoritmo.id_municipio;
                        worksheet.Cells[row, 3].Value = algoritmo.comunidad;

                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells.AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    // Devolver el archivo Excel como resultado de la acción
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_algoritmos.xlsx");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al imprimir el catálogo de algoritmos en Excel: {ex.Message}";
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
        public async Task<IActionResult> ConfirmarEliminacion(string id)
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


    }
}


