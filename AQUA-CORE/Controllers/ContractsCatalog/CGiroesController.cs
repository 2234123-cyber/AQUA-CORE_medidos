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


        public CGiroesController(IRepositorioGiro repositorioGiro)
        {

            this._repositoriogiro = repositorioGiro;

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
                var listadoAlgoritmos = await _repositoriogiro.ObtenerListado();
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
                        worksheet.Cells[row, 1].Value = algoritmo.IDCodGir;
                        worksheet.Cells[row, 2].Value = algoritmo.codgir;
                        worksheet.Cells[row, 3].Value = algoritmo.Descripcion;
                        worksheet.Cells[row, 4].Value = algoritmo.N_Usuarios;
                        worksheet.Cells[row, 5].Value = algoritmo.pro_anual;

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


    }
}


