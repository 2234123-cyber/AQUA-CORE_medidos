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

            // Se crea un MemoryStream para almacenar el PDF generado
            MemoryStream ms = new MemoryStream();

            // Se crea un escritor PDF y un documento PDF utilizando iTextSharp

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);


            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));


            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Situacion").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));
            table1.AddCell(cell1);
            doc.Add(table1);

            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);
            //aqui se genera la tabla 
            Table _table = new Table(5).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            // Se añaden los encabezados de la tabla

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Clave"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Situacion"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Algoritmo"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Tipo"));

           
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

            doc.Add(_table);

            doc.Close();


            byte[] bytesStream = ms.ToArray();
            ms = new MemoryStream();
            ms.Write(bytesStream, 0, bytesStream.Length);
            ms.Position = 0;

            return new FileStreamResult(ms, "application/pdf");
        }


        //TERMINA PDF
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
