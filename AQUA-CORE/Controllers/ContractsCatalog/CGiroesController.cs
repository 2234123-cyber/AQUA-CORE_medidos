using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.ContractsCatalog
{
    public class CGiroesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CGiroesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CGiroes
        List<CGiro> listGiro;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listGiro = _context.CGiros.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var gir = listGiro.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CGiros.OrderBy(e => e.IdcodGir).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(gir);
            //Paginación
        }

        // GET: CGiroes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CGiros == null)
            {
                return NotFound();
            }

            var cTurnD = await _context.CGiros
                .FirstOrDefaultAsync(m => m.IdcodGir == id);
            if (cTurnD == null)
            {
                return NotFound();
            }

            return View(cTurnD);
        }

        // GET: CGiroes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CGiroes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdcodGir,Codgir,Descripcion,NUsuarios,ProAnual")] CGiro cTurnC)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTurnC);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTurnC);
        }

        // GET: CGiroes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CGiros == null)
            {
                return NotFound();
            }

            var cTurnE = await _context.CGiros.FindAsync(id);
            if (cTurnE == null)
            {
                return NotFound();
            }
            return View(cTurnE);
        }

        // POST: CGiroes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdcodGir,Codgir,Descripcion,NUsuarios,ProAnual")] CGiro cTurnE)
        {
            if (id != cTurnE.IdcodGir)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTurnE);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CGiroExists(cTurnE.IdcodGir))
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
            return View(cTurnE);
        }

        // GET: CGiroes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CGiros == null)
            {
                return NotFound();
            }

            var cTurnD2 = await _context.CGiros
                .FirstOrDefaultAsync(m => m.IdcodGir == id);
            if (cTurnD2 == null)
            {
                return NotFound();
            }

            return View(cTurnD2);
        }

        // POST: CGiroes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CGiros == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CGiros'  is null.");
            }
            var cTurn = await _context.CGiros.FindAsync(id);
            if (cTurn != null)
            {
                _context.CGiros.Remove(cTurn);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CGiroExists(int id)
        {
          return (_context.CGiros?.Any(e => e.IdcodGir == id)).GetValueOrDefault();
        }
    }
}
