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

namespace AQUA_CORE.Controllers
{
    public class SectoresController : Controller
    {
        private readonly IRepositorioSectores _repositorioSectores;

        public SectoresController(IRepositorioSectores repositorioSectores)
        {
            _repositorioSectores = repositorioSectores;
        }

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
        public async Task<IActionResult> Editar(Sectores sector)
        {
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
                var listadoSectores = await _repositorioSectores.ObtenerListado();

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Inicializa el documento PDF
                    var pdfWriter = new PdfWriter(memoryStream);
                    var pdfDocument = new PdfDocument(pdfWriter);
                    var document = new Document(pdfDocument);

                    // Agrega el encabezado
                    document.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO")
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetFontSize(12));

                    // Agrega la fecha
                    Paragraph fecha = new Paragraph(DateTime.Now.ToString("dd/MM/yyyy"))
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SetFontSize(10);
                    document.Add(fecha);

                    // Agrega un título
                    document.Add(new Paragraph("Catálogo de Sectores")
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetFontSize(14)
                        .SetMarginTop(20));

                    // Crea una tabla para los datos de los sectores
                    var tabla = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

                    // Establece estilos para las celdas de la tabla
                    Style headerCellStyle = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetTextAlignment(TextAlignment.CENTER);
                    Style dataCellStyle = new Style().SetTextAlignment(TextAlignment.CENTER);

                    // Agrega las cabeceras de la tabla
                    tabla.AddHeaderCell(new Cell().Add(new Paragraph("#")).AddStyle(headerCellStyle));
                    tabla.AddHeaderCell(new Cell().Add(new Paragraph("Clave Sector")).AddStyle(headerCellStyle));
                    tabla.AddHeaderCell(new Cell().Add(new Paragraph("Descripción")).AddStyle(headerCellStyle));

                    // Rellena la tabla con los datos
                    int contador = 1;
                    foreach (var sector in listadoSectores)
                    {
                        tabla.AddCell(new Cell().Add(new Paragraph(contador.ToString())).AddStyle(dataCellStyle));
                        tabla.AddCell(new Cell().Add(new Paragraph(sector.claveSec)).AddStyle(dataCellStyle));
                        tabla.AddCell(new Cell().Add(new Paragraph(sector.descripcion)).AddStyle(dataCellStyle));
                        contador++;
                    }

                    document.Add(tabla);
                    document.Close();

                    byte[] bytes = memoryStream.ToArray();
                    memoryStream.Close();

                    // Devuelve el documento PDF
                    return File(bytes, "application/pdf");
                }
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

                // Crear un nuevo paquete Excel
                using (var package = new ExcelPackage())
                {
                    // Crear una nueva hoja de trabajo
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoSectores");

                    // Establecer los encabezados de las columnas
                    worksheet.Cells[1, 1].Value = "Clave Sector";
                    worksheet.Cells[1, 2].Value = "Descripción";

                    // Rellenar la hoja de trabajo con los datos de los sectores
                    int row = 2;
                    foreach (var sector in listadoSectores)
                    {
                        worksheet.Cells[row, 1].Value = sector.claveSec;
                        worksheet.Cells[row, 2].Value = sector.descripcion;
                        row++;
                    }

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