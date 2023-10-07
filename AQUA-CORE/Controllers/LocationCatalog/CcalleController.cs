 using AQUA_CORE.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;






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
        public ActionResult Index()
        {
            var calle = _dbCcalle.CCalles.ToList();
            return View(calle);
        }
        public async Task<IActionResult> Imprimir()
        {
           // var calle = _dbCcalle.CCalles.ToList();
           // return View(calle);
            return new ViewAsPdf("Imprimir" ,_dbCcalle.CCalles.ToList())
            {

            };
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
