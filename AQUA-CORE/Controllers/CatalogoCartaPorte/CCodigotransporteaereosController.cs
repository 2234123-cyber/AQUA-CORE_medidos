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
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Document = iText.Layout.Document;
using OfficeOpenXml;
using System.Diagnostics;
using AQUA_CORE.Servicios;
using System.IO;

namespace AQUA_CORE.Controllers.CatalogoCartaPorte
{
    public class CCodigotransporteaereosController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private const string URL_EXCEL = "Reportes Excel/ReporteCodigoTransporte.xlsx";
        private const string MIMETYPE_XLXS = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        public CCodigotransporteaereosController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CCodigotransporteaereos
        List<CCodigotransporteaereo> listOfTransp;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfTransp = _context.CCodigotransporteaereos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var Transp = listOfTransp.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CCodigotransporteaereos.OrderBy(e => e.IdtransAereo).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(Transp);
            //Paginación
        }



        public ActionResult Pdf()
        {
            //Variable string igualado con DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("MM-dd-yyyy");

            MemoryStream ms = new MemoryStream();

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument, PageSize.LETTER.Rotate());
            doc.SetMargins(75, 35, 70, 35);


            doc.Add(new Paragraph("COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO").SetTextAlignment(TextAlignment.CENTER).SetFontSize(11));
            doc.Add(new Paragraph(date1).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(9));


            Table table1 = new Table(1).UseAllAvailableWidth();
            Cell cell1 = new Cell().Add(new Paragraph("Reporte de Transporte Aereo").SetFontSize(9).SetTextAlignment(TextAlignment.CENTER).SetBorder(Border.NO_BORDER));

            table1.AddCell(cell1);

            doc.Add(table1);

            //Style es dato el cual contiene las configuraciones de las celdas para utilizarlas en diferentes partes del documento
            Style styleCell = new Style().SetBackgroundColor(ColorConstants.LIGHT_GRAY).SetFontSize(9);

            //aqui se genera la tabla 
            Table _table = new Table(7).UseAllAvailableWidth();
            Cell _cell = new Cell().Add(new Paragraph("#"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Clave"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Nacionalidad"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Aerolinea"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Designador"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Fecha de inicio de la vigencia"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Fecha de finalizacion de la vigencia"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));


            //lista que Obtiene los datos de la base de datos de acuerdo al id para colocarlos en lista
            List<CCodigotransporteaereo> model = _context.CCodigotransporteaereos.Where(t => t.IdtransAereo > 0).ToList();

            //se extraen los datos a la variable modelo anteriormente mostrada con los item
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Clave).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Nacionalidad).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Aerolinea).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Designador).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Fivigencia.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Ffvigencia.ToString()).SetFontSize(8));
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


        public async Task<IActionResult> DescargarExcel()
        {


            byte[] data;
            Stopwatch stopwatch = Stopwatch.StartNew();
            List<CCodigotransporteaereo> lista = await _context.CCodigotransporteaereos.ToListAsync();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            stopwatch.Stop();


            stopwatch.Restart();
            using var paquete = new ExcelPackage(URL_EXCEL);
            using var hoja = paquete.Workbook.Worksheets[0];



            int i = 0, fila = 5;

            foreach (CCodigotransporteaereo item in lista)
            {
                hoja.Cells[fila, 1].Value = ++i;
                hoja.Cells[fila, 2].Value = item.Clave;
                hoja.Cells[fila, 3].Value = item.Nacionalidad;
                hoja.Cells[fila, 4].Value = item.Aerolinea;
                hoja.Cells[fila, 5].Value = item.Designador;
                hoja.Cells[fila, 6].Value = item.Fivigencia.ToString("dd-MM-yyyy"); 
                hoja.Cells[fila, 7].Value = item.Ffvigencia.ToString("dd-MM-yyyy");

                fila++;


            }
            stopwatch.Stop();

            data = paquete.GetAsByteArray();
            return File(data, MIMETYPE_XLXS, "Reporte");


        }




        // GET: CCodigotransporteaereos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CCodigotransporteaereos == null)
            {
                return NotFound();
            }

            var cCodigotransporteaereo = await _context.CCodigotransporteaereos
                .FirstOrDefaultAsync(m => m.IdtransAereo == id);
            if (cCodigotransporteaereo == null)
            {
                return NotFound();
            }

            return View(cCodigotransporteaereo);
        }

        // GET: CCodigotransporteaereos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CCodigotransporteaereos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtransAereo,Clave,Nacionalidad,Aerolinea,Designador,Fivigencia,Ffvigencia")] CCodigotransporteaereo cCodigotransporteaereo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cCodigotransporteaereo);
              
                await _context.SaveChangesAsync();
                
                return RedirectToAction(nameof(Index));
                



            }
            return View(cCodigotransporteaereo);
        }

        // GET: CCodigotransporteaereos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CCodigotransporteaereos == null)
            {
                return NotFound();
            }

            var cCodigotransporteaereo = await _context.CCodigotransporteaereos.FindAsync(id);
            if (cCodigotransporteaereo == null)
            {
                return NotFound();
            }
            return View(cCodigotransporteaereo);
        }

        // POST: CCodigotransporteaereos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtransAereo,Clave,Nacionalidad,Aerolinea,Designador,Fivigencia,Ffvigencia")] CCodigotransporteaereo cCodigotransporteaereo)
        {
            if (id != cCodigotransporteaereo.IdtransAereo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cCodigotransporteaereo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CCodigotransporteaereoExists(cCodigotransporteaereo.IdtransAereo))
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
            return View(cCodigotransporteaereo);
        }

        // GET: CCodigotransporteaereos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CCodigotransporteaereos == null)
            {
                return NotFound();
            }

            var cCodigotransporteaereo = await _context.CCodigotransporteaereos
                .FirstOrDefaultAsync(m => m.IdtransAereo == id);
            if (cCodigotransporteaereo == null)
            {
                return NotFound();
            }

            return View(cCodigotransporteaereo);
        }

        // POST: CCodigotransporteaereos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CCodigotransporteaereos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CCodigotransporteaereos'  is null.");
            }
            var cCodigotransporteaereo = await _context.CCodigotransporteaereos.FindAsync(id);
            if (cCodigotransporteaereo != null)
            {
                _context.CCodigotransporteaereos.Remove(cCodigotransporteaereo);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CCodigotransporteaereoExists(int id)
        {
          return (_context.CCodigotransporteaereos?.Any(e => e.IdtransAereo == id)).GetValueOrDefault();
        }
    }
}
