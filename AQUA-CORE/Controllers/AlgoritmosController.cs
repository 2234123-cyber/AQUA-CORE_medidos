using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using Microsoft.AspNetCore.Mvc;
using Document = iText.Layout.Document;
using iText.Layout.Borders;


namespace AQUA_CORE.Controllers
{
    public class AlgoritmosController : Controller
    {

        private readonly IRepositorioAlgoritmos repositorioalgoritmos;


        public AlgoritmosController(IRepositorioAlgoritmos repoitorioAlgoritmos)
        {

            this.repositorioalgoritmos = repoitorioAlgoritmos;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await repositorioalgoritmos.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.clave).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(Algoritmos modeloAlgoritmos)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmos);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            repositorioalgoritmos.CrearAsync(modeloAlgoritmos);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositorioalgoritmos.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, Algoritmos modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.clave)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await repositorioalgoritmos.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositorioalgoritmos.ObtenerDetalleAsync(id);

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

            // Se obtiene la lista completa de rutas
            var listadoAlgoritmos  = await repositorioalgoritmos.ObtenerListado();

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
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Rutas").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));
            table1.AddCell(cell1);
            doc.Add(table1);

            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);
            //aqui se genera la tabla 
            Table _table = new Table(6).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            // Se añaden los encabezados de la tabla

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Clave"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Descripcion"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Accion"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Numero de Meses"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));

            _cell = new Cell().Add(new Paragraph("Cambiar Estado"));

            _table.AddHeaderCell(_cell.AddStyle(styleCell));



            List<Algoritmos> model = listadoAlgoritmos.Where(algoritmo => algoritmo.clave != 0).ToList();


            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.clave.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Descripcion.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Accion.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.NodeMeses.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.CambiarEstado.ToString()).SetFontSize(8));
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






        public async Task<IActionResult> Eliminar(string id)
        {
            try
            {
                var sector = await repositorioalgoritmos.ObtenerDetalleAsync(id);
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
                var sector = await repositorioalgoritmos.ObtenerDetalleAsync(id);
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
                await repositorioalgoritmos.EliminarAsync(id);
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
    

