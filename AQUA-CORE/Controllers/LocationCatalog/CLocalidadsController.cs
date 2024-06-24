using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using iText.Commons.Actions.Contexts;
using System.IO;

namespace AQUA_CORE.Controllers.LocationCatalog
{
    public class CLocalidadsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _contextLocalidad;

        public CLocalidadsController(DbA8c8a1Aquan6Context context)
        {
            _contextLocalidad = context;
        }

        // GET: CLocalidads
        List<CLocalidad> listLoc;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listLoc = _contextLocalidad.CLocalidads.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var uloc = listLoc.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _contextLocalidad.CLocalidads.OrderBy(e => e.Idlocalidad).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(uloc);
            //Paginación
        }

        public ActionResult Pdf()
        {
            //Variable string igualado con DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("MM-dd-yyyy");

            MemoryStream ms = new MemoryStream();

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER);
            doc.SetMargins(75, 35, 70, 35);


            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));


            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Calles").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));

            table1.AddCell(cell1);

            doc.Add(table1);

            //Style es dato el cual contiene las configuraciones de las celdas para utilizarlas en diferentes partes del documento
            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);

            //aqui se genera la tabla 
            Table _table = new Table(4).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("C Localidad"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("C Estado"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Descripción"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
          


            //lista que Obtiene los datos de la base de datos de acuerdo al id para colocarlos en lista
            List<CLocalidad> model = _contextLocalidad.CLocalidads.Where(t => t.Idlocalidad > 0).ToList();

            //se extraen los datos a la variable modelo anteriormente mostrada con los item
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.CLocalidad1).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.CEstado.ToString()).SetFontSize(8));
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

        // GET: CLocalidads/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _contextLocalidad.CLocalidads == null)
            {
                return NotFound();
            }

            var cLocalidad = await _contextLocalidad.CLocalidads
                .FirstOrDefaultAsync(m => m.Idlocalidad == id);
            if (cLocalidad == null)
            {
                return NotFound();
            }

            return View(cLocalidad);
        }

        // GET: CLocalidads/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CLocalidads/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idlocalidad,CLocalidad1,CEstado,Descripcion")] CLocalidad cLocalidad)
        {
            if (ModelState.IsValid)
            {
                _contextLocalidad.Add(cLocalidad); 
               
                await _contextLocalidad.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cLocalidad);
        }

        // GET: CLocalidads/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _contextLocalidad.CLocalidads == null)
            {
                return NotFound();
            }

            var cLocalidad = await _contextLocalidad.CLocalidads.FindAsync(id);
            if (cLocalidad == null)
            {
                return NotFound();
            }
            return View(cLocalidad);
        }

        // POST: CLocalidads/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idlocalidad,CLocalidad1,CEstado,Descripcion")] CLocalidad cLocalidad)
        {
            if (id != cLocalidad.Idlocalidad)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _contextLocalidad.Update(cLocalidad);
                    await _contextLocalidad.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CLocalidadExists(cLocalidad.Idlocalidad))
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
            return View(cLocalidad);
        }

        // GET: CLocalidads/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _contextLocalidad.CLocalidads == null)
            {
                return NotFound();
            }

            var cLocalidad = await _contextLocalidad.CLocalidads
                .FirstOrDefaultAsync(m => m.Idlocalidad == id);
            if (cLocalidad == null)
            {
                return NotFound();
            }

            return View(cLocalidad);
        }

        // POST: CLocalidads/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_contextLocalidad.CLocalidads == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CLocalidads'  is null.");
            }
            var cLocalidad = await _contextLocalidad.CLocalidads.FindAsync(id);
            if (cLocalidad != null)
            {
                _contextLocalidad.CLocalidads.Remove(cLocalidad);
            }
            
            await _contextLocalidad.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CLocalidadExists(int id)
        {
          return (_contextLocalidad.CLocalidads?.Any(e => e.Idlocalidad == id)).GetValueOrDefault();
        }
    }
}
