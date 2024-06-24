using AQUA_CORE.Models;
using iText.Commons.Actions.Contexts;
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


namespace AQUA_CORE.Controllers.CatalogLocation
{
    public class CcalleController : Controller
    {

        private readonly DbA8c8a1Aquan6Context _dbCcalle;


        public CcalleController(DbA8c8a1Aquan6Context context)
        {
            _dbCcalle = context;
        }



        // GET: CcalleController
        List<CCalle> listWalk;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listWalk = _dbCcalle.CCalles.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var Walk = listWalk.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _dbCcalle.CCalles.OrderBy(e => e.IdCalle).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(Walk);
            //Paginación
        }


        public ActionResult Pdf()
        {
            //Variable string igualado con DateTime para obtener la fecha
            string date1 = DateTime.UtcNow.ToString("MM-dd-yyyy");
            
            MemoryStream ms = new MemoryStream();

            PdfWriter pw = new PdfWriter(ms);
            PdfDocument pdfDocument = new PdfDocument(pw);
            Document doc = new Document(pdfDocument,PageSize.LETTER);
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
            _cell = new Cell().Add(new Paragraph("Id Calle"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Nombre"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));
            _cell = new Cell().Add(new Paragraph("Numero de Usuarios"));
            _table.AddHeaderCell(_cell.AddStyle(styleCell));


            //lista que Obtiene los datos de la base de datos de acuerdo al id para colocarlos en lista
            List <CCalle> model = _dbCcalle.CCalles.Where(t => t.Id > 0).ToList();

            //se extraen los datos a la variable modelo anteriormente mostrada con los item
            int x = 0;
            foreach (var item in model)
            {
                x++;
                _cell = new Cell().Add(new Paragraph(x.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.IdCalle).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.Nombre).SetFontSize(8));
                _table.AddCell(_cell);
                _cell = new Cell().Add(new Paragraph(item.NUsuarios.ToString()).SetFontSize(8));
                _table.AddCell(_cell);
            }

            doc.Add(_table);

            doc.Close();

            
            byte[] bytesStream = ms.ToArray();
            ms = new MemoryStream();
            ms.Write(bytesStream, 0,bytesStream.Length);
            ms.Position = 0;

            return new FileStreamResult(ms, "application/pdf");
        }


        // GET: CcalleController/Details/5
        public async Task<IActionResult> Detailscalle(int? Id)
        { 

            // var rolesUsuario = _context.Roles.ToList();
            // var NombUsuario = _context.Estadosusuarios.ToList();
            if (Id == 0 || _dbCcalle.CCalles == null)
            {
                return NotFound();
            }

            var calle1 = await _dbCcalle.CCalles.FirstOrDefaultAsync(m => m.Id == Id);
            if (calle1 == null)
            {
                return NotFound();
            }
            return View(calle1);
        }



        // GET: CcalleController/Create
        public ActionResult Createcalle()
        {
            var viewModelCcalle = new CCalle(); // Crea una instancia del modelo de vista
            return View(viewModelCcalle); // Pasa el modelo de vista a la vista

        }

        // POST: CcalleController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Createcalle(CCalle nuevaCalle)
        {


            _dbCcalle.CCalles.Add(nuevaCalle);
            _dbCcalle.SaveChanges();

            return RedirectToAction("Index");

        }

        // GET: CcalleController/Edit/5
        public ActionResult Editcalle(int Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            var calle2 = _dbCcalle.CCalles.Find(Id);
            if (calle2 == null)
            {
                return NotFound();
            }

            return View(calle2);



        }

        // POST: CcalleController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editcalle(CCalle editarCalle)
        {
            _dbCcalle.CCalles.Update(editarCalle);
            _dbCcalle.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: CcalleController/Delete/5
        public ActionResult Deletecalle(int Id)
        {
            if (Id == null || _dbCcalle.CCalles == null)
            {
                return NotFound();
            }
            var calle3 = _dbCcalle.CCalles.Find(Id);
            if (calle3 == null)
            {
                return NotFound();
            }

            return View(calle3);
        }

        // POST: CcalleController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deletecalle(CCalle eliminarCalle)
        {
            if (eliminarCalle == null)
            {
                return NotFound();
            }
            _dbCcalle.CCalles.Remove(eliminarCalle);
            _dbCcalle.SaveChanges();
            return RedirectToAction("Index");
        }
    }

   
 
}
