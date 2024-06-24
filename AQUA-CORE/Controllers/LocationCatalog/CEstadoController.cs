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

namespace AQUA_CORE.Controllers.LocationCatalog
{
    public class CEstadoController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CEstadoController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CEstado
        List<CEstado> listEst;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listEst = _context.CEstados.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var est = listEst.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CEstados.OrderBy(e => e.Idestado).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(est);
            //Paginación
        }

        public ActionResult Pdf()
        {
            //Variable string igualada a DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("MM-dd-yyyy");

            MemoryStream ms = new MemoryStream();

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);


            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));


            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Estados").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));

            table1.AddCell(cell1);

            doc.Add(table1);

            //Style es dato el cual contiene las configuraciones de las celdas para utilizarlas en diferentes partes del documento
            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);

            //aqui se genera la tabla 
            Table _table = new Table(4).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Estado"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("ID Pais"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph(" Estado"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));


            //lista que Obtiene los datos de la base de datos de acuerdo al id para colocarlos en lista
            List<CEstado> model = _context.CEstados.Where(t => t.Idestado > 0).ToList();

            //se extraen los datos a la variable modelo anteriormente mostrada con los item
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Estado.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Idpais.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.CEstado1.ToString()).SetFontSize(8));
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
        // GET: CEstado/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CEstados == null)
            {
                return NotFound();
            }

            var cEstado = await _context.CEstados
                .FirstOrDefaultAsync(m => m.Idestado == id);
            if (cEstado == null)
            {
                return NotFound();
            }

            return View(cEstado);
        }

        // GET: CEstado/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CEstado/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idestado,Estado,Idpais,CEstado1")] CEstado cEstado)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cEstado);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View(cEstado);
        }

        // GET: CEstado/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CEstados == null)
            {
                return NotFound();
            }

            var cEstado = await _context.CEstados.FindAsync(id);
            if (cEstado == null)
            {
                return NotFound();
            }
            return View(cEstado);
        }

        // POST: CEstado/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idestado,Estado,Idpais,CEstado1")] CEstado cEstado)
        {
            if (id != cEstado.Idestado)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cEstado);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CEstadoExists(cEstado.Idestado))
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
            return View(cEstado);
        }

        // GET: CEstado/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CEstados == null)
            {
                return NotFound();
            }

            var cEstado = await _context.CEstados
                .FirstOrDefaultAsync(m => m.Idestado == id);
            if (cEstado == null)
            {
                return NotFound();
            }

            return View(cEstado);
        }

        // POST: CEstado/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CEstados == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CEstados'  is null.");
            }
            var cEstado = await _context.CEstados.FindAsync(id);
            if (cEstado != null)
            {
                _context.CEstados.Remove(cEstado);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CEstadoExists(int id)
        {
          return (_context.CEstados?.Any(e => e.Idestado == id)).GetValueOrDefault();
        }
    }
}
