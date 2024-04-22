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




using System.Collections.Generic;


namespace AQUA_CORE.Controllers
{
    public class FuentesAbastecimientoController : Controller
    {
        private readonly IRepositorioFuentesAbastecimiento repositorioFuentesAbastecimiento;

        public FuentesAbastecimientoController(IRepositorioFuentesAbastecimiento repositorioFuentesAbastecimiento)
        {
            this.repositorioFuentesAbastecimiento = repositorioFuentesAbastecimiento;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var listadoFuentesAbastecimiento = await repositorioFuentesAbastecimiento.ObtenerListado();
            var elementosPag = listadoFuentesAbastecimiento.Skip((page - 1) * pageSize).Take(pageSize);

            // Paginación
            int count = listadoFuentesAbastecimiento.Count(); // Número total de elementos
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(elementosPag);
        }
        //PDF
        public async Task<IActionResult> Pdf()
        {

            //Variable string igualado con DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");
 

            // Se obtiene la lista completa de fuentes
            var listadoRutas = await repositorioFuentesAbastecimiento.ObtenerListado();

            // Obtener el logotipo de la empresa
            byte[] logotipoBytes = await repositorioFuentesAbastecimiento.ObtenerLogotipoEmpresaAsync();

        

            // Se crea un MemoryStream para almacenar el PDF generado
            MemoryStream ms = new MemoryStream();

            // Se crea un escritor PDF y un documento PDF utilizando iTextSharp
            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);



            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11).SetBold());
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9).SetBold());

            // Obtener el nombre de la empresa desde la base de datos
            string nombreEmpresa = await repositorioFuentesAbastecimiento.ObtenerNombreEmpresaAsync();

            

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
            Cell cell1 = new Cell().Add(new Paragraph("REPORTE DE FUENTES DE ABASTECIMIENTOS").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER).SetBold());

            table1.AddCell(cell1);
            doc.Add(table1);

            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);
            //aqui se genera la tabla 
            Table _table = new Table(4).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#").SetBold());
            // Se añaden los encabezados de la tabla

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("ID Fuente").SetBold());

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Nombre de la Fuente").SetBold());

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Metros Cubicos").SetBold());

            _table.AddHeaderCell(_cell.AddStyle(styleCell));

            List<FuentesAbastecimiento> model = listadoRutas.Where(ruta => !string.IsNullOrEmpty(ruta.id_fuente)).ToList();

            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.id_fuente.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.NombreFuenteAbastecimiento.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.MetrosCubicos.ToString()).SetFontSize(8));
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





        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(FuentesAbastecimiento modeloFuentesAbastecimiento)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloFuentesAbastecimiento);
            }

            await repositorioFuentesAbastecimiento.CrearAsync(modeloFuentesAbastecimiento);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositorioFuentesAbastecimiento.ObtenerDetalleAsync(id);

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

            var NombreFuenteAbastecimiento = await repositorioFuentesAbastecimiento.ObtenerDetalleAsync(id);

            if (NombreFuenteAbastecimiento == null)
            {
                return NotFound();
            }

            return View(NombreFuenteAbastecimiento);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(string id, FuentesAbastecimiento modeloFuentesAbastecimiento)
        {
            if (id != modeloFuentesAbastecimiento.id_fuente)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloFuentesAbastecimiento);
            }

            await repositorioFuentesAbastecimiento.ModificarAsync(modeloFuentesAbastecimiento);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await repositorioFuentesAbastecimiento.EliminarAsync(id);

            return RedirectToAction("Index");
        }
    }
}
