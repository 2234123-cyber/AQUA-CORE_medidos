using AQUA_CORE.Models;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using System.Reflection.Metadata;
using Document = iText.Layout.Document;
using OfficeOpenXml;
using System.Diagnostics;
using System.IO;

namespace AQUA_CORE.Controllers.CatalogoCompras
{
    public class CClaveunidadpesoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private const string URL_EXCEL = "Reportes Excel/Reportes.xlsx";
        private const string MIMETYPE_XLXS = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        public CClaveunidadpesoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CClaveunidadpesoes
        List<CClaveunidadpeso> listClavPes;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listClavPes = _context.CClaveunidadpesos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var ClavPes = listClavPes.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CClaveunidadpesos.OrderBy(e => e.Idpeso).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(ClavPes);
            //Paginación
        }

        public async Task<IActionResult> DescargarExcel()
        {


            byte[] data;
            Stopwatch stopwatch = Stopwatch.StartNew();
            List<CClaveunidadpeso> lista = await _context.CClaveunidadpesos.ToListAsync();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            stopwatch.Stop();


            stopwatch.Restart();
            using var paquete = new ExcelPackage(URL_EXCEL);
            using var hoja = paquete.Workbook.Worksheets[1];



            int i = 0, fila = 5;

            foreach (CClaveunidadpeso item in lista)
            {
                hoja.Cells[fila, 1].Value = ++i;
                hoja.Cells[fila, 2].Value = item.ClaveUnidad;
                hoja.Cells[fila, 3].Value = item.Nombre;
                hoja.Cells[fila, 4].Value = item.Descripcion;
                hoja.Cells[fila, 5].Value = item.Nota;
                hoja.Cells[fila, 6].Value = item.Fivigencia.ToString("dd-MM-yyyy");
                hoja.Cells[fila, 7].Value = item.Ffvigencia.ToString("dd-MM-yyyy");
                hoja.Cells[fila, 8].Value = item.Simbolo;
                hoja.Cells[fila, 9].Value = item.Bandera;


                fila++;


            }
            stopwatch.Stop();

            data = paquete.GetAsByteArray();
            return File(data, MIMETYPE_XLXS, "Reporte.xlsx");


        }



        public ActionResult Pdf()
        {
            //Variable string igualado con DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

            MemoryStream ms = new MemoryStream();

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);


            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));


            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Clave undida de peso").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));

            table1.AddCell(cell1);

            doc.Add(table1);

            //Style es dato el cual contiene las configuraciones de las celdas para utilizarlas en diferentes partes del documento
            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);

            //aqui se genera la tabla 
            Table _table = new Table(9).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Clave"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Nombre"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Descripcion"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Nota"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Fecha de inicio de la vigencia"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Fecha de finalizcion de la vigencia"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Simbolo"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Bandera"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));


            //lista que Obtiene los datos de la base de datos de acuerdo al id para colocarlos en lista
            List<CClaveunidadpeso> model = _context.CClaveunidadpesos.Where(t => t.Idpeso > 0).ToList();

            //se extraen los datos a la variable modelo anteriormente mostrada con los item
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.ClaveUnidad.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Nombre.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Descripcion.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Nota.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Fivigencia.ToString("dd-MM-yyyy")).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Ffvigencia.ToString("dd-MM-yyyy")).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Simbolo.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Bandera.ToString()).SetFontSize(8));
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

        // GET: CClaveunidadpesoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CClaveunidadpesos == null)
            {
                return NotFound();
            }

            var cClaveunidadpeso = await _context.CClaveunidadpesos
                .FirstOrDefaultAsync(m => m.Idpeso == id);
            if (cClaveunidadpeso == null)
            {
                return NotFound();
            }

            return View(cClaveunidadpeso);
        }

        // GET: CClaveunidadpesoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CClaveunidadpesoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idpeso,ClaveUnidad,Nombre,Descripcion,Nota,Fivigencia,Ffvigencia,Simbolo,Bandera")] CClaveunidadpeso cClaveunidadpeso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cClaveunidadpeso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cClaveunidadpeso);
        }

        // GET: CClaveunidadpesoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CClaveunidadpesos == null)
            {
                return NotFound();
            }

            var cClaveunidadpeso = await _context.CClaveunidadpesos.FindAsync(id);
            if (cClaveunidadpeso == null)
            {
                return NotFound();
            }
            return View(cClaveunidadpeso);
        }

        // POST: CClaveunidadpesoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idpeso,ClaveUnidad,Nombre,Descripcion,Nota,Fivigencia,Ffvigencia,Simbolo,Bandera")] CClaveunidadpeso cClaveunidadpeso)
        {
            if (id != cClaveunidadpeso.Idpeso)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cClaveunidadpeso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CClaveunidadpesoExists(cClaveunidadpeso.Idpeso))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cClaveunidadpeso);
        }

        // GET: CClaveunidadpesoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CClaveunidadpesos == null)
            {
                return NotFound();
            }

            var cClaveunidadpeso = await _context.CClaveunidadpesos
                .FirstOrDefaultAsync(m => m.Idpeso == id);
            if (cClaveunidadpeso == null)
            {
                return NotFound();
            }

            return View(cClaveunidadpeso);
        }

        // POST: CClaveunidadpesoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CClaveunidadpesos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CClaveunidadpesos'  is null.");
            }
            var cClaveunidadpeso = await _context.CClaveunidadpesos.FindAsync(id);
            if (cClaveunidadpeso != null)
            {
                _context.CClaveunidadpesos.Remove(cClaveunidadpeso);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CClaveunidadpesoExists(int id)
        {
          return (_context.CClaveunidadpesos?.Any(e => e.Idpeso == id)).GetValueOrDefault();
        }
    }
}
