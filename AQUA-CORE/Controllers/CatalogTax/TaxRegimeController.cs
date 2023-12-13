using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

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

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CRegimenfiscals == null)
            {
                return NotFound();
            }

            var cRegimenfiscal = await _context.CRegimenfiscals
                .FirstOrDefaultAsync(m => m.IdregimenFiscal == id);
            if (cRegimenfiscal == null)
            {
                return NotFound();
            }

            return View(cRegimenfiscal);
        }


        // GET: TaxRegimeController/Create
        public ActionResult Create()
        {           

            var viewModelUsuario = new CRegimenfiscal(); // Crea una instancia del modelo de vista
            return View(viewModelUsuario); // Pasa el modelo de vista a la vista
          
        }

        // POST: TaxRegimeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CRegimenfiscal regime)
        {
            try
            {
               
                _context.CRegimenfiscals.Add(regime);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            catch
            {
                return View(regime);
            }
        }

        // GET: TaxRegimeController/Edit/5
        public ActionResult Edit(int id)
        {
            var viewModel = _context.CRegimenfiscals.Find(id); // Crea una instancia del modelo de vista
            return View(viewModel);
        }

        // POST: TaxRegimeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CRegimenfiscal regime)
        {
            try
            {
                _context.Update(regime);
                _context.SaveChanges();

                return RedirectToAction("Details" , new {id=regime.IdregimenFiscal});
            }
            catch
            {
                return View();
            }
        }

        // GET: TaxRegimeController/Delete/5
        public ActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = _context.CRegimenfiscals.FirstOrDefault(p => p.IdregimenFiscal == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: TaxRegimeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var product = _context.CRegimenfiscals.Find(id);
                if (product == null)
                {
                    return NotFound();
                }

                _context.CRegimenfiscals.Remove(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
