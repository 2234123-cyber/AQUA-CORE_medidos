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
    public class CFormapagoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CFormapagoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CFormapagoes
        List<CFormapago> listFormC;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listFormC = _context.CFormapagos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var formC = listFormC.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CFormapagos.OrderBy(e => e.IdformaPago).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(formC);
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
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Formas de Pago").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));

            table1.AddCell(cell1);

            doc.Add(table1);

            //Style es dato el cual contiene las configuraciones de las celdas para utilizarlas en diferentes partes del documento
            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);

            //aqui se genera la tabla 
            Table _table = new Table(3).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Clave de Forma de Pago"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Descripcion"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));



            //lista que Obtiene los datos de la base de datos de acuerdo al id para colocarlos en lista
            List<CFormapago> model = _context.CFormapagos.Where(t => t.IdformaPago > 0).ToList();

            //se extraen los datos a la variable modelo anteriormente mostrada con los item
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.ClaveFormaPago.ToString()).SetFontSize(8));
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

        // GET: CFormapagoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CFormapagos == null)
            {
                return NotFound();
            }

            var cFormapago = await _context.CFormapagos
                .FirstOrDefaultAsync(m => m.IdformaPago == id);
            if (cFormapago == null)
            {
                return NotFound();
            }

            return View(cFormapago);
        }

        // GET: CFormapagoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CFormapagoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdformaPago,ClaveFormaPago,Descripcion")] CFormapago cFormapago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cFormapago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cFormapago);
        }

        // GET: CFormapagoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CFormapagos == null)
            {
                return NotFound();
            }

            var cFormapago = await _context.CFormapagos.FindAsync(id);
            if (cFormapago == null)
            {
                return NotFound();
            }
            return View(cFormapago);
        }

        // POST: CFormapagoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdformaPago,ClaveFormaPago,Descripcion")] CFormapago cFormapago)
        {
            if (id != cFormapago.IdformaPago)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cFormapago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CFormapagoExists(cFormapago.IdformaPago))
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
            return View(cFormapago);
        }

        // GET: CFormapagoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CFormapagos == null)
            {
                return NotFound();
            }

            var cFormapago = await _context.CFormapagos
                .FirstOrDefaultAsync(m => m.IdformaPago == id);
            if (cFormapago == null)
            {
                return NotFound();
            }

            return View(cFormapago);
        }

        // POST: CFormapagoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CFormapagos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CFormapagos'  is null.");
            }
            var cFormapago = await _context.CFormapagos.FindAsync(id);
            if (cFormapago != null)
            {
                _context.CFormapagos.Remove(cFormapago);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CFormapagoExists(int id)
        {
            return (_context.CFormapagos?.Any(e => e.IdformaPago == id)).GetValueOrDefault();
        }
    }
}
