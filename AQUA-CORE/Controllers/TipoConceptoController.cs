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

namespace AQUA_CORE.Controllers
{
    public class TipoConceptoController : Controller
    {

        private readonly IRepositorioTipoConcepto repositoriotipoconcepto;


        public TipoConceptoController(IRepositorioTipoConcepto repositoriotipoconcepto)
        {

            this.repositoriotipoconcepto = repositoriotipoconcepto;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await repositoriotipoconcepto.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.idc_tipoconcepto).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CTipoConcepto modeloTipoConcepto)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(modeloTipoConcepto);
            //}

            // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            //await repositoriotipoconcepto.CrearAsync(modeloTipoConcepto);
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await repositoriotipoconcepto.CrearAsync(modeloTipoConcepto);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente.");
                return View(modeloTipoConcepto);
            }
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositoriotipoconcepto.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(string id, CTipoConcepto modeloTipoConcepto)
        {
            if (id != modeloTipoConcepto.idc_tipoconcepto)
            {
                return NotFound();
            }

            //if (!ModelState.IsValid)
            //{
            //    return View(modeloTipoConcepto);
            //}

            //await repositoriotipoconcepto.ModificarAsync(modeloTipoConcepto);

            try
            {
                await repositoriotipoconcepto.ModificarAsync(modeloTipoConcepto);
                Console.WriteLine("Datos modificados correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Error al modificar el tipo de concepto: {ex.Message}");
                return View(modeloTipoConcepto);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositoriotipoconcepto.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }




        public async Task<IActionResult> Pdf()
        {
            //Variable string igualado con DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");




            // Obtener el logotipo de la empresa
            byte[] logotipoBytes = await repositoriotipoconcepto.ObtenerLogotipoEmpresaAsync();

            // Se crea un MemoryStream para almacenar el PDF generado
            MemoryStream ms = new MemoryStream();

            // Se crea un escritor PDF y un documento PDF utilizando iTextSharp
            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);

            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));

            // Se obtiene la lista completa de rutas
            var listadoAlgoritmos = await repositoriotipoconcepto.ObtenerListado();

            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            string nombreEmpresa = await repositoriotipoconcepto.ObtenerNombreEmpresaAsync();


            // Agregar el nombre de la empresa al documento PDF
            doc.Add(new Paragraph(nombreEmpresa).SetTextAlignment(TextAlignment.CENTER).SetFontSize(10).SetBold());



            if (logotipoBytes == null || logotipoBytes.Length == 0)
            {
                // Manejar el caso en que el logotipo no se cargue correctamente
                return BadRequest("No se pudo cargar el logotipo de la empresa.");
            }

            // Convertir el logotipo a ImageData para usarlo en el PDF
            ImageData logotipoData = ImageDataFactory.Create(logotipoBytes);

            // Crear el documento PDF y agregar el logotipo
            Image logo = new Image(logotipoData).ScaleToFit(50, 50); // Ajusta el tamaño según sea necesario
            doc.Add(logo);
            doc.Add(new Paragraph("\n"));



            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Rutas").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));
            table1.AddCell(cell1);
            doc.Add(table1);

            // Establecer formato de encabezados de la tabla
            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9).SetBold();

            // Agregar bordes a la tabla
            Table _table = new Table(6).UseAllAvailableWidth();
            _table.SetBorder(Border.NO_BORDER);

            // Agregar encabezados de la tabla
            _table.AddHeaderCell(new Cell().Add(new Paragraph("#").SetFontSize(9).SetBold()).AddStyle(styleCell));
            _table.AddHeaderCell(new Cell().Add(new Paragraph("ID Tipo Concepto").SetFontSize(9).SetBold()).AddStyle(styleCell));
            _table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFontSize(9).SetBold()).AddStyle(styleCell));


            // Ajustar tamaño de letra y agregar contenido a la tabla
            int x = 0;
            foreach (var item in listadoAlgoritmos)
            {
                x++;
                _table.AddCell(new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8)));
                _table.AddCell(new Cell().Add(new Paragraph(item.idc_tipoconcepto.ToString()).SetFontSize(8)));
                _table.AddCell(new Cell().Add(new Paragraph(item.descripicion.ToString()).SetFontSize(8)));
              
            }

            doc.Add(_table);

            doc.Close();

            byte[] bytesStream = ms.ToArray();
            ms = new MemoryStream();
            ms.Write(bytesStream, 0, bytesStream.Length);
            ms.Position = 0;

            return new FileStreamResult(ms, "application/pdf");
        }



        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var listadoAlgoritmos = await repositoriotipoconcepto.ObtenerListado();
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
                    worksheet.Cells[2, 1].Value = "ID Tipo de Concepto";
                    worksheet.Cells[2, 2].Value = "Descripción";
            

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A2:E2"])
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
                        worksheet.Cells[row, 1].Value = algoritmo.idc_tipoconcepto;
                        worksheet.Cells[row, 2].Value = algoritmo.descripicion;
                     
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
                ViewBag.ErrorMessage = $"Error al imprimir el catálogo de Tipo Concepto en Excel: {ex.Message}";
                return View("Error");
            }
        }




        //public async Task<IActionResult> Eliminar(string id)
        //{
        //    try
        //    {
        //        var sector = await repositoriotipoconcepto.ObtenerDetalleAsync(id);
        //        if (sector == null)
        //        {
        //            return NotFound();
        //        }
        //        return View(sector);
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
        //        return View("Error");
        //    }
        //}

        //[HttpPost, ActionName("Eliminar")]
        //[ValidateAntiForgeryToken]
        //[HttpPost]
        //public async Task<IActionResult> ConfirmarEliminacion(string id)
        //{
        //    try
        //    {
        //        var sector = await repositoriotipoconcepto.ObtenerDetalleAsync(id);
        //        if (sector == null)
        //        {
        //            return NotFound();
        //        }
        //        return View(sector);
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
        //        return View("Error");
        //    }
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[ActionName("EliminarConfirmado")]
        //public async Task<IActionResult> EliminarConfirmado(string id)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
        //        return View("Error");
        //    }
        //}


        public async Task<IActionResult> Eliminar(string id)
        {
            try
            {
                var sector = await repositoriotipoconcepto.ObtenerDetalleAsync(id);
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
        public async Task<IActionResult> EliminarConfirmado(string id)
        {
            try
            {
                var sector = await repositoriotipoconcepto.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await repositoriotipoconcepto.EliminarAsync(id);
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



