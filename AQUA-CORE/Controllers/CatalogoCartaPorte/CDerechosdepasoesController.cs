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
        public async Task<IActionResult> Index()
        {
              return _context.CDerechosdepasos != null ? 
                          View(await _context.CDerechosdepasos.ToListAsync()) :
                          Problem("Entity set 'DbA8c8a1Aquan6Context.CDerechosdepasos'  is null.");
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
