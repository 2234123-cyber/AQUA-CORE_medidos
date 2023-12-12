using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.CatalogoCartaPorte
{
    public class CDerechosdepasoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CDerechosdepasoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CDerechosdepasoes
        List<CDerechosdepaso> listOfDer;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfDer = _context.CDerechosdepasos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var Der = listOfDer.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CDerechosdepasos.OrderBy(e => e.Idderecho).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(Der);
            //Paginación
        }

        // GET: CDerechosdepasoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CDerechosdepasos == null)
            {
                return NotFound();
            }

            var cDerechosdepaso = await _context.CDerechosdepasos
                .FirstOrDefaultAsync(m => m.Idderecho == id);
            if (cDerechosdepaso == null)
            {
                return NotFound();
            }

            return View(cDerechosdepaso);
        }

        // GET: CDerechosdepasoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CDerechosdepasoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idderecho,ClavePaso,DerechoPaso,Entre,Hasta,OtorgaRecibe,Concesionario,Fivigencia,Ffvigencia")] CDerechosdepaso cDerechosdepaso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cDerechosdepaso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cDerechosdepaso);
        }

        // GET: CDerechosdepasoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CDerechosdepasos == null)
            {
                return NotFound();
            }

            var cDerechosdepaso = await _context.CDerechosdepasos.FindAsync(id);
            if (cDerechosdepaso == null)
            {
                return NotFound();
            }
            return View(cDerechosdepaso);
        }

        // POST: CDerechosdepasoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idderecho,ClavePaso,DerechoPaso,Entre,Hasta,OtorgaRecibe,Concesionario,Fivigencia,Ffvigencia")] CDerechosdepaso cDerechosdepaso)
        {
            if (id != cDerechosdepaso.Idderecho)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cDerechosdepaso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CDerechosdepasoExists(cDerechosdepaso.Idderecho))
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
            return View(cDerechosdepaso);
        }

        // GET: CDerechosdepasoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CDerechosdepasos == null)
            {
                return NotFound();
            }

            var cDerechosdepaso = await _context.CDerechosdepasos
                .FirstOrDefaultAsync(m => m.Idderecho == id);
            if (cDerechosdepaso == null)
            {
                return NotFound();
            }

            return View(cDerechosdepaso);
        }

        // POST: CDerechosdepasoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CDerechosdepasos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CDerechosdepasos'  is null.");
            }
            var cDerechosdepaso = await _context.CDerechosdepasos.FindAsync(id);
            if (cDerechosdepaso != null)
            {
                _context.CDerechosdepasos.Remove(cDerechosdepaso);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CDerechosdepasoExists(int id)
        {
          return (_context.CDerechosdepasos?.Any(e => e.Idderecho == id)).GetValueOrDefault();
        }
    }
}
