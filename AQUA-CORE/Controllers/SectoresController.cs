using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using OfficeOpenXml;
using iText.Kernel.Colors;
using iText.IO.Image;
using iText.Kernel.Geom;
using OfficeOpenXml.Style;
using Image = iText.Layout.Element.Image;

namespace AQUA_CORE.Controllers
{
    public class SectoresController : Controller
    {
        private readonly IRepositorioSectores _repositorioSectores;

        public SectoresController(IRepositorioSectores repositorioSectores)
        {
            _repositorioSectores = repositorioSectores;
        }

        [HttpGet("UbicacionMedidor/Index")]
        public async Task<IActionResult> Index()
        {
            try
            {
                var listadoSectores = await _repositorioSectores.ObtenerListado();
                return View(listadoSectores);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cargar la lista de sectores: {ex.Message}";
                return View("Error");
            }
        }
 
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Sectores sector)
        {
            if (ModelState.IsValid)
            {
                await _repositorioSectores.CrearAsync(sector);
                return RedirectToAction(nameof(Index));
            }
            return View(sector);
        }

        public async Task<IActionResult> Detalles(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
                if (sector == null)
                {
                    return NotFound();
                }
                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al obtener detalles del sector: {ex.Message}";
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
                if (sector == null)
                {
                    return NotFound();
                }
                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cargar la información para edición: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(string claveSec, Sectores sector)
        {
            if (claveSec != sector.claveSec)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _repositorioSectores.ActualizarAsync(sector);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Error al actualizar el sector: {ex.Message}";
                    return View("Error");
                }
            }
            return View(sector);
        }



        public async Task<IActionResult> Eliminar(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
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
        public async Task<IActionResult> ConfirmarEliminacion(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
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
        public async Task<IActionResult> EliminarConfirmado(string claveSec)
        {
            try
            {
                await _repositorioSectores.EliminarAsync(claveSec);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> ImprimirCatalogo()
        {
            try
            {
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                var listadoSectores = await _repositorioSectores.ObtenerListado();
                byte[] logotipoBytes = await _repositorioSectores.ObtenerLogotipoEmpresaAsync();

                MemoryStream ms = new MemoryStream();

                PdfWriter pw = new PdfWriter(ms);
                PdfDocument pdfDocument = new PdfDocument(pw);
                Document doc = new Document(pdfDocument, PageSize.LETTER);
                doc.SetMargins(75, 35, 70, 35);

                doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(11));
                doc.Add(new Paragraph(date1)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetFontSize(9));

                string nombreEmpresa = "Nombre de la empresa";
                doc.Add(new Paragraph(nombreEmpresa)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(10)
                    .SetBold());

                if (logotipoBytes == null || logotipoBytes.Length == 0)
                {
                    return BadRequest("No se pudo cargar el logotipo de la empresa.");
                }

                ImageData logotipoData = ImageDataFactory.Create(logotipoBytes);
                Image logo = new Image(logotipoData).ScaleToFit(70, 70);
                doc.Add(logo);
               // doc.Add(new Paragraph("\n"));

                doc.Add(new Paragraph("Catálogo de Sectores")
                    .SetFontSize(14)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginTop(20));

                Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

                Cell headerCell1 = new Cell().Add(new Paragraph("#")).SetTextAlignment(TextAlignment.CENTER).SetFontSize(9);
                Cell headerCell2 = new Cell().Add(new Paragraph("Clave Sector")).SetTextAlignment(TextAlignment.CENTER).SetFontSize(9);
                Cell headerCell3 = new Cell().Add(new Paragraph("Descripción")).SetTextAlignment(TextAlignment.CENTER).SetFontSize(9);
                headerCell1.SetBackgroundColor(new DeviceRgb(169, 169, 169)); // Gris fuerte
                headerCell2.SetBackgroundColor(new DeviceRgb(169, 169, 169)); // Gris fuerte
                headerCell3.SetBackgroundColor(new DeviceRgb(169, 169, 169)); // Gris fuerte
                table.AddHeaderCell(headerCell1);
                table.AddHeaderCell(headerCell2);
                table.AddHeaderCell(headerCell3);

                int contador = 1;
                foreach (var sector in listadoSectores)
                {
                    Cell cell1 = new Cell().Add(new Paragraph(contador.ToString())).SetTextAlignment(TextAlignment.CENTER).SetFontSize(8);
                    Cell cell2 = new Cell().Add(new Paragraph(sector.claveSec)).SetTextAlignment(TextAlignment.CENTER).SetFontSize(8);
                    Cell cell3 = new Cell().Add(new Paragraph(sector.descripcion)).SetTextAlignment(TextAlignment.CENTER).SetFontSize(8);
                    table.AddCell(cell1);
                    table.AddCell(cell2);
                    table.AddCell(cell3);
                    contador++;
                }

                doc.Add(table);
                doc.Close();

                byte[] bytesStream = ms.ToArray();
                ms = new MemoryStream();
                ms.Write(bytesStream, 0, bytesStream.Length);
                ms.Position = 0;

                return new FileStreamResult(ms, "application/pdf");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al imprimir el catálogo de sectores: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var listadoSectores = await _repositorioSectores.ObtenerListado();
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                // Crear un nuevo paquete Excel
                using (var package = new ExcelPackage())
                {
                    // Crear una nueva hoja de trabajo
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoSectores");

                    // Establecer el título
                    worksheet.Cells["C1:E1"].Merge = true;
                    worksheet.Cells["C1"].Value = "Listado de Sectores";
                    worksheet.Cells["C1"].Style.Font.Bold = true;
                    worksheet.Cells["C1"].Style.Font.Size = 14;
                    worksheet.Cells["C1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(1).Height = 20;

                    // Establecer la fecha
                    worksheet.Cells["C2:E2"].Merge = true;
                    worksheet.Cells["C2"].Value = date1;
                    worksheet.Cells["C2"].Style.Font.Bold = true;
                    worksheet.Cells["C2"].Style.Font.Size = 10;
                    worksheet.Cells["C2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(2).Height = 15;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:F3"].Merge = true;
                    worksheet.Cells["A3"].Value = "COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO";
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Row(3).Height = 15;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "Clave Sector";
                    worksheet.Cells[5, 2].Value = "Descripción";
                    worksheet.Row(5).Height = 20;

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:B5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Rellenar la hoja de trabajo con los datos de los sectores
                    int row = 6;
                    foreach (var sector in listadoSectores)
                    {
                        worksheet.Cells[row, 1].Value = sector.claveSec;
                        worksheet.Cells[row, 2].Value = sector.descripcion;
                        worksheet.Row(row).Height = 15;
                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    // Devolver el archivo Excel como resultado de la acción
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_sectores.xlsx");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al imprimir el catálogo de sectores en Excel: {ex.Message}";
                return View("Error");
            }
        }
    }
}