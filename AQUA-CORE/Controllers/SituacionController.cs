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

            // Paginación
            //int count = listadoSituacion.Count(); // Número total de elementos
            int count = listadoSituacion.OrderBy(e => e.Clave).Count();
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
            var listadoSituacion = await repositorioSituacion.ObtenerListado();
            // Obtener el logotipo de la empresa
            byte[] logotipoBytes = await repositorioSituacion.ObtenerLogotipoEmpresaAsync();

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
            string nombreEmpresa = await repositorioSituacion.ObtenerNombreEmpresaAsync();

            // Agregar el nombre de la empresa al documento PDF
            doc.Add(new Paragraph(nombreEmpresa).SetTextAlignment(TextAlignment.CENTER).SetFontSize(10).SetBold());

            if(logotipoBytes == null || logotipoBytes.Length == 0)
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
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Situacion").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));
            table1.AddCell(cell1);
            doc.Add(table1);

            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);
            //aqui se genera la tabla 
            // Crear el objeto de la tabla y definir el número de columnas
            Table _table = new Table(5).UseAllAvailableWidth();

            // Crear y agregar la celda para el encabezado "#"
            Cell _cell = new Cell().Add(new Paragraph("#"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));

            // Crear y agregar la celda para el encabezado "Clave"
            _cell = new Cell().Add(new Paragraph("Clave"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));

            // Crear y agregar la celda para el encabezado "Situacion"
            _cell = new Cell().Add(new Paragraph("Situacion"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));

            // Crear y agregar la celda para el encabezado "Algoritmo"
            _cell = new Cell().Add(new Paragraph("Algoritmo"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));

            // Crear y agregar la celda para el encabezado "Tipo"
            _cell = new Cell().Add(new Paragraph("Tipo"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell)); // Asegúrate de agregar esta línea

            // Ahora, agregar las celdas de datos a la tabla
            List<Situacion> model = listadoSituacion.Where(situacion => !string.IsNullOrEmpty(situacion.Clave)).ToList();

            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Clave.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Descripcion.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Algoritmo.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Tipo.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
            }

            // Agregar la tabla al documento
            doc.Add(_table);

            doc.Close();


            byte[] bytesStream = ms.ToArray();
            ms = new MemoryStream();
            ms.Write(bytesStream, 0, bytesStream.Length);
            ms.Position = 0;

            return new FileStreamResult(ms, "application/pdf");
        }


        //TERMINA PDF

   

        //Termina exel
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
