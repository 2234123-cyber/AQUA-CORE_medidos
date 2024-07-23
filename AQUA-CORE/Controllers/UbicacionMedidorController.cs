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

namespace AQUA_CORE.Controllers.ReadingsCatalog
{
    public class UbicacionMedidorController : Controller
    {
        private readonly IRepositorioUbicacionMedidor _repositorioUbicacionMedidor;


        public UbicacionMedidorController(IRepositorioUbicacionMedidor RepositorioUbicacionMedidor)
        {

            this._repositorioUbicacionMedidor = RepositorioUbicacionMedidor;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioUbicacionMedidor.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.id_ubiMedidor).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CUbicacionMedidor modeloUbicacionMedidor)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloUbicacionMedidor);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _repositorioUbicacionMedidor.CrearAsync(modeloUbicacionMedidor);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CUbicacionMedidor modeloUbicacionMedidor)
        {
            if (id != modeloUbicacionMedidor.id_ubiMedidor)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloUbicacionMedidor);
            }

            await _repositorioUbicacionMedidor.ModificarAsync(modeloUbicacionMedidor);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);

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
                var listadoAlgoritmos = await _repositorioUbicacionMedidor.ObtenerListado();
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoUbicacionMedidor");

                    // Establecer el título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Ubicacion de Medidor";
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
                    worksheet.Cells[5, 1].Value = "ID Ubicación de Medidor";
                    worksheet.Cells[5, 2].Value = "Descripción";
            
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
                        worksheet.Cells[row, 1].Value = algoritmo.id_ubiMedidor;
                        worksheet.Cells[row, 2].Value = algoritmo.Descripcion;
                       
                       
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
            try
            {
                var sector = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);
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
        [HttpPost]
        public async Task<IActionResult> ConfirmarEliminacion(string id)
        {
            try
            {
                var sector = await _repositorioUbicacionMedidor.ObtenerDetalleAsync(id);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("EliminarConfirmado")]
        public async Task<IActionResult> EliminarConfirmado(string id)
        {
            try
            {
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
