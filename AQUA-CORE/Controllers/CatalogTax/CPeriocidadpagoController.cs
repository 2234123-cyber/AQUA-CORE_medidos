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
using System.IO;
using System.Reflection.Metadata;
using Document = iText.Layout.Document;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CPeriocidadpagoController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CPeriocidadpagoController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CPeriocidadpago
        List<CPeriocidadpago> listPerPag;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listPerPag = _context.CPeriocidadpagos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var perPag = listPerPag.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CPeriocidadpagos.OrderBy(e => e.IdperiocidadPago).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(perPag);
            //Paginación
        }
        public ActionResult Pdf()
        {
            //Variable estrin con igualado DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("MM-dd-yyyy");

            MemoryStream ms = new MemoryStream();

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);


            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));


            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Perocidad").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));

            table1.AddCell(cell1);

            doc.Add(table1);

            //Style es dato el cual contiene las configuraciones de las celdas para utilizarlas en diferentes partes del documento
            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);

            //aqui se genera la tabla 
            Table _table = new Table(3).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Clave de Perocidad"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Descripcion"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
          


            //lista que Obtiene los datos de la base de datos de acuerdo al id para colocarlos en lista
            List<CPeriocidadpago> model = _context.CPeriocidadpagos.Where(t => t.IdperiocidadPago > 0).ToList();

            //se extraen los datos a la variable modelo anteriormente mostrada con los item
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.ClavePeriocidad.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Descripcion.ToString()).SetFontSize(8));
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


        // GET: CPeriocidadpago/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CPeriocidadpagos == null)
            {
                return NotFound();
            }

            var cPeriocidadpago = await _context.CPeriocidadpagos
                .FirstOrDefaultAsync(m => m.IdperiocidadPago == id);
            if (cPeriocidadpago == null)
            {
                return NotFound();
            }

            return View(cPeriocidadpago);
        }

        // GET: CPeriocidadpago/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CPeriocidadpago/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdperiocidadPago,ClavePeriocidad,Descripcion")] CPeriocidadpago cPeriocidadpago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cPeriocidadpago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cPeriocidadpago);
        }

        // GET: CPeriocidadpago/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CPeriocidadpagos == null)
            {
                return NotFound();
            }

            var cPeriocidadpago = await _context.CPeriocidadpagos.FindAsync(id);
            if (cPeriocidadpago == null)
            {
                return NotFound();
            }
            return View(cPeriocidadpago);
        }

        // POST: CPeriocidadpago/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdperiocidadPago,ClavePeriocidad,Descripcion")] CPeriocidadpago cPeriocidadpago)
        {
            if (id != cPeriocidadpago.IdperiocidadPago)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cPeriocidadpago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CPeriocidadpagoExists(cPeriocidadpago.IdperiocidadPago))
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
            return View(cPeriocidadpago);
        }

        // GET: CPeriocidadpago/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CPeriocidadpagos == null)
            {
                return NotFound();
            }

            var cPeriocidadpago = await _context.CPeriocidadpagos
                .FirstOrDefaultAsync(m => m.IdperiocidadPago == id);
            if (cPeriocidadpago == null)
            {
                return NotFound();
            }

            return View(cPeriocidadpago);
        }

        // POST: CPeriocidadpago/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CPeriocidadpagos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CPeriocidadpagos'  is null.");
            }
            var cPeriocidadpago = await _context.CPeriocidadpagos.FindAsync(id);
            if (cPeriocidadpago != null)
            {
                _context.CPeriocidadpagos.Remove(cPeriocidadpago);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CPeriocidadpagoExists(int id)
        {
          return (_context.CPeriocidadpagos?.Any(e => e.IdperiocidadPago == id)).GetValueOrDefault();
        }
    }
}
