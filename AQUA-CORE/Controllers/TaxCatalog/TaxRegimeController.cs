using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AQUA_CORE.Controllers.TaxCatalog
{
    public class TaxRegimeController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        
        public TaxRegimeController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }
        // GET: TaxRegimeController
        List<CRegimenfiscal> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CRegimenfiscals.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CRegimenfiscals.OrderBy(e => e.IdregimenFiscal).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }
        // GET: TaxRegimeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TaxRegimeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TaxRegimeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TaxRegimeController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TaxRegimeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TaxRegimeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TaxRegimeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
