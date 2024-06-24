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
using iText.IO.Image;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Image = iText.Layout.Element.Image;

namespace AQUA_CORE.Controllers
{
    public class SituacionController : Controller
    {
        private readonly IRepositorioSituacion repositorioSituacion;

        public SituacionController(IRepositorioSituacion repositorioSituaciones)
        {
            this.repositorioSituacion = repositorioSituaciones;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoSituacion = await repositorioSituacion.ObtenerListado();
            var elementosPag = listadoSituacion.Skip((page - 1) * pageSize).Take(pageSize);

            int count = listadoSituacion.OrderBy(e => e.Clave).Count();
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(elementosPag);
        }

        // Generación de PDF
        public async Task<IActionResult> Pdf()
        {
            string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");
            var listadoSituacion = await repositorioSituacion.ObtenerListado();
            byte[] logotipoBytes = await repositorioSituacion.ObtenerLogotipoEmpresaAsync();

            MemoryStream ms = new MemoryStream();
            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);

            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));

            string nombreEmpresa = await repositorioSituacion.ObtenerNombreEmpresaAsync();
            doc.Add(new Paragraph(nombreEmpresa).SetTextAlignment(TextAlignment.CENTER).SetFontSize(10).SetBold());

            if (logotipoBytes == null || logotipoBytes.Length == 0)
            {
                return BadRequest("No se pudo cargar el logotipo de la empresa.");
            }

            ImageData logotipoData = ImageDataFactory.Create(logotipoBytes);
            Image logo = new Image(logotipoData).ScaleToFit(50, 50);
            doc.Add(logo);
            doc.Add(new Paragraph("\n"));

            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Situacion").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));
            table1.AddCell(cell1);
            doc.Add(table1);

            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);
            Table _table = new Table(5).UseAllAvailableWidth();

            _table.AddHeaderCell(new Cell().Add(new Paragraph("#")).AddStyle(styleCell));
            _table.AddHeaderCell(new Cell().Add(new Paragraph("Clave")).AddStyle(styleCell));
            _table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción")).AddStyle(styleCell));
            _table.AddHeaderCell(new Cell().Add(new Paragraph("Algoritmo")).AddStyle(styleCell));
            _table.AddHeaderCell(new Cell().Add(new Paragraph("Tipo")).AddStyle(styleCell));

            List<Situacion> model = listadoSituacion.Where(situacion => !string.IsNullOrEmpty(situacion.Clave)).ToList();
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _table.AddCell(new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8)));
                _table.AddCell(new Cell().Add(new Paragraph(item.Clave.ToString()).SetFontSize(8)));
                _table.AddCell(new Cell().Add(new Paragraph(item.Descripcion.ToString()).SetFontSize(8)));
                _table.AddCell(new Cell().Add(new Paragraph(item.Algoritmo.ToString()).SetFontSize(8)));
                _table.AddCell(new Cell().Add(new Paragraph(item.Tipo.ToString()).SetFontSize(8)));
            }

            doc.Add(_table);
            doc.Close();

            byte[] bytesStream = ms.ToArray();
            ms = new MemoryStream();
            ms.Write(bytesStream, 0, bytesStream.Length);
            ms.Position = 0;

            return new FileStreamResult(ms, "application/pdf");
        }

        // Generación de Excel
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var listadoSituacion = await repositorioSituacion.ObtenerListado();
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoSituacion");

                    // Establecer el título
                    worksheet.Cells["C1:E1"].Merge = true;
                    worksheet.Cells["C1"].Value = "Listado de Situacion";
                    worksheet.Cells["C1"].Style.Font.Bold = true;
                    worksheet.Cells["C1"].Style.Font.Size = 14;
                    worksheet.Cells["C1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    // Encabezados de columnas
                    worksheet.Cells["A2"].Value = "#";
                    worksheet.Cells["B2"].Value = "Clave";
                    worksheet.Cells["C2"].Value = "Descripción";
                    worksheet.Cells["D2"].Value = "Algoritmo";
                    worksheet.Cells["E2"].Value = "Tipo";

                    // Aplicar estilos a los encabezados
                    using (var range = worksheet.Cells["A2:E2"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    }

                    // Agregar datos
                    int row = 3;
                    int contador = 1;
                    foreach (var situacion in listadoSituacion)
                    {
                        worksheet.Cells[row, 1].Value = contador;
                        worksheet.Cells[row, 2].Value = situacion.Clave;
                        worksheet.Cells[row, 3].Value = situacion.Descripcion;
                        worksheet.Cells[row, 4].Value = situacion.Algoritmo;
                        worksheet.Cells[row, 5].Value = situacion.Tipo;
                        row++;
                        contador++;
                    }

                    // Ajustar ancho de columnas
                    worksheet.Column(1).Width = 5;
                    worksheet.Column(2).Width = 15;
                    worksheet.Column(3).Width = 50;
                    worksheet.Column(4).Width = 20;
                    worksheet.Column(5).Width = 20;

                    var result = new FileStreamResult(new MemoryStream(package.GetAsByteArray()), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                    {
                        FileDownloadName = $"CatalogoSituacion_{date1}.xlsx"
                    };

                    return result;
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al imprimir el catálogo de situación en Excel: {ex.Message}";
                return View("Error");
            }
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Situacion modeloSituacion)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloSituacion);
            }

            repositorioSituacion.CrearAsync(modeloSituacion);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(string Clave)
        {
            if (Clave == null)
            {
                return NotFound();
            }

            var situacion = await repositorioSituacion.ObtenerDetalleAsync(Clave);
            if (situacion == null)
            {
                return NotFound();
            }

            return View(situacion);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(string Clave, Situacion modeloSituacion)
        {
            if (Clave != modeloSituacion.Clave)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloSituacion);
            }

            await repositorioSituacion.ModificarAsync(modeloSituacion);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string Clave)
        {
            if (Clave == null)
            {
                return NotFound();
            }

            var situacionDetalle = await repositorioSituacion.ObtenerDetalleAsync(Clave);
            if (situacionDetalle == null)
            {
                return NotFound();
            }

            return View(situacionDetalle);
        }

        public async Task<IActionResult> Eliminar(string Clave)
        {
            if (Clave == null)
            {
                return NotFound();
            }

            await repositorioSituacion.EliminarAsync(Clave);
            return RedirectToAction("Index");
        }
    }
}
