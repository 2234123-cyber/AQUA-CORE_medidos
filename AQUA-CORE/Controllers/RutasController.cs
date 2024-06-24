using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Layout.Properties;
using iText.Layout.Element;
using Microsoft.AspNetCore.Mvc;
using Document = iText.Layout.Document;


using System.Collections.Generic;
using iText.IO.Image;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using Image = iText.Layout.Element.Image;

namespace AQUA_CORE.Controllers
{
    public class RutasController : Controller
    {
        private readonly IRepositorioRutas repositorioRutas;
      

        public RutasController(IRepositorioRutas repositorioRutas)
        {

            this.repositorioRutas = repositorioRutas;
        
        }
        

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoRutas = await repositorioRutas.ObtenerListado();
            var elementosPag = listadoRutas.Skip((page - 1) * pageSize).Take(pageSize);

            // Paginación
            int count = listadoRutas.Count(); // Número total de elementos
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(elementosPag);
        }
        //PDF
        public async Task<IActionResult> Pdf()
        {
            //Variable string igualado con DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

            // Se obtiene la lista completa de rutas
            var listadoRutas = await repositorioRutas.ObtenerListado();

            // Obtener los bytes del logo

            // Obtener el logotipo de la empresa
            byte[] logotipoBytes = await repositorioRutas.ObtenerLogotipoEmpresaAsync();



            // Se crea un MemoryStream para almacenar el PDF generado
            MemoryStream ms = new MemoryStream();



            // Se crea un escritor PDF y un documento PDF utilizando iTextSharp

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);

            
            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));

            // Obtener el nombre de la empresa desde la base de datos
            string nombreEmpresa = await repositorioRutas.ObtenerNombreEmpresaAsync();



            // Agregar el nombre de la empresa al documento PDF
            //doc.Add(new Paragraph(nombreEmpresa).SetTextAlignment(TextAlignment.CENTER).SetFontSize(10).SetBold());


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
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Rutas").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
            table1.AddCell(cell1);
            doc.Add(table1);

            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);
            //aqui se genera la tabla 
            Table _table = new Table(10).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            // Se añaden los encabezados de la tabla

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("IDRuta"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Ruta"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("IDRegion"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("TomaLec"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Capturas"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Calculo"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Aplicacion"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Cierre"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Num Usuarios"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));

            List<Rutas> model = listadoRutas.Where(ruta => !string.IsNullOrEmpty(ruta.Id)).ToList();


            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Id.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Nombre.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.IdRegion.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.TomaLec.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Captura.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Calculo.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Aplicacion.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Cierre.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.NUsuarios.ToString()).SetFontSize(8));
                _table.AddCell(_cell);


            }

            doc.Add(_table);

            doc.Close();


            byte[] bytesStream = ms.ToArray();
            ms = new MemoryStream();
            ms.Write(bytesStream, 0, bytesStream.Length);
            ms.Position = 0;

            return new FileStreamResult(ms, "application/pdf");
        }

        //excel

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var listadoRutas = await repositorioRutas.ObtenerListado();
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoRutas");

                    // Establecer el título
                    worksheet.Cells["A1:I1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Rutas";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Establecer la fecha
                    worksheet.Cells["A2:I2"].Merge = true;
                    worksheet.Cells["A2"].Value = date1;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:I3"].Merge = true;
                    worksheet.Cells["A3"].Value = "COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO";
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID Ruta";
                    worksheet.Cells[5, 2].Value = "Nombre";
                    worksheet.Cells[5, 3].Value = "ID Región";
                    worksheet.Cells[5, 4].Value = "Toma Lec";
                    worksheet.Cells[5, 5].Value = "Capturas";
                    worksheet.Cells[5, 6].Value = "Cálculo";
                    worksheet.Cells[5, 7].Value = "Aplicación";
                    worksheet.Cells[5, 8].Value = "Cierre";
                    worksheet.Cells[5, 9].Value = "Número de Usuarios";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:I5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Rellenar la hoja de trabajo con los datos de las rutas
                    int row = 6;
                    foreach (var ruta in listadoRutas)
                    {
                        worksheet.Cells[row, 1].Value = ruta.Id;
                        worksheet.Cells[row, 2].Value = ruta.Nombre;
                        worksheet.Cells[row, 3].Value = ruta.IdRegion;
                        worksheet.Cells[row, 4].Value = ruta.TomaLec;
                        worksheet.Cells[row, 5].Value = ruta.Captura;
                        worksheet.Cells[row, 6].Value = ruta.Calculo;
                        worksheet.Cells[row, 7].Value = ruta.Aplicacion;
                        worksheet.Cells[row, 8].Value = ruta.Cierre;
                        worksheet.Cells[row, 9].Value = ruta.NUsuarios;
                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells.AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    // Devolver el archivo Excel como resultado de la acción
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_rutas.xlsx");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al imprimir el catálogo de rutas en Excel: {ex.Message}";
                return View("Error");
            }
        }



        //
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Rutas modeloRuta)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloRuta);
            }

            await repositorioRutas.CrearAsync(modeloRuta);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositorioRutas.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositorioRutas.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(string id, Rutas modeloRuta)
        {
            if (id != modeloRuta.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloRuta);
            }

            await repositorioRutas.ModificarAsync(modeloRuta);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await repositorioRutas.EliminarAsync(id);

            return RedirectToAction("Index");
        }
    }
}
