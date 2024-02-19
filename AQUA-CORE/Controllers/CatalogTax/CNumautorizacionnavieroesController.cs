using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;


namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CNumautorizacionnavieroesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CNumautorizacionnavieroesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CNumautorizacionnaviero> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CNumautorizacionnavieros.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CNumautorizacionnavieros.OrderBy(e => e.Idanaviero).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CNumautorizacionnavieroes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CNumautorizacionnavieros == null)
            {
                return NotFound();
            }

            var cNumautorizacionnaviero = await _context.CNumautorizacionnavieros
                .FirstOrDefaultAsync(m => m.Idanaviero == id);
            if (cNumautorizacionnaviero == null)
            {
                return NotFound();
            }

            return View(cNumautorizacionnaviero);
        }

        // GET: CNumautorizacionnavieroes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CNumautorizacionnavieroes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idanaviero,NumAutorizado,Fivigencia,Ffvigencia")] CNumautorizacionnaviero cNumautorizacionnaviero)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cNumautorizacionnaviero);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cNumautorizacionnaviero);
        }

        // GET: CNumautorizacionnavieroes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CNumautorizacionnavieros == null)
            {
                return NotFound();
            }

            var cNumautorizacionnaviero = await _context.CNumautorizacionnavieros.FindAsync(id);
            if (cNumautorizacionnaviero == null)
            {
                return NotFound();
            }
            return View(cNumautorizacionnaviero);
        }

        // POST: CNumautorizacionnavieroes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idanaviero,NumAutorizado,Fivigencia,Ffvigencia")] CNumautorizacionnaviero cNumautorizacionnaviero)
        {
            if (id != cNumautorizacionnaviero.Idanaviero)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cNumautorizacionnaviero);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CNumautorizacionnavieroExists(cNumautorizacionnaviero.Idanaviero))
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
            return View(cNumautorizacionnaviero);
        }

        // GET: CNumautorizacionnavieroes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CNumautorizacionnavieros == null)
            {
                return NotFound();
            }

            var cNumautorizacionnaviero = await _context.CNumautorizacionnavieros
                .FirstOrDefaultAsync(m => m.Idanaviero == id);
            if (cNumautorizacionnaviero == null)
            {
                return NotFound();
            }

            return View(cNumautorizacionnaviero);
        }

        // POST: CNumautorizacionnavieroes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CNumautorizacionnavieros == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CNumautorizacionnavieros'  is null.");
            }
            var cNumautorizacionnaviero = await _context.CNumautorizacionnavieros.FindAsync(id);
            if (cNumautorizacionnaviero != null)
            {
                _context.CNumautorizacionnavieros.Remove(cNumautorizacionnaviero);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CNumautorizacionnavieroExists(int id)
        {
            return (_context.CNumautorizacionnavieros?.Any(e => e.Idanaviero == id)).GetValueOrDefault();
        }
    }
}
