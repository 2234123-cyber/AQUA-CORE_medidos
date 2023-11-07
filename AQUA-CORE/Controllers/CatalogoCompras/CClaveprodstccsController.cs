using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.CatalogoCompras
{
    public class CClaveprodstccsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CClaveprodstccsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CClaveprodstccs
        public async Task<IActionResult> Index()
        {
              return _context.CClaveprodstccs != null ? 
                          View(await _context.CClaveprodstccs.ToListAsync()) :
                          Problem("Entity set 'DbA8c8a1Aquan6Context.CClaveprodstccs'  is null.");
        }

        // GET: CClaveprodstccs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CClaveprodstccs == null)
            {
                return NotFound();
            }

            var cClaveprodstcc = await _context.CClaveprodstccs
                .FirstOrDefaultAsync(m => m.IdclaveStcc == id);
            if (cClaveprodstcc == null)
            {
                return NotFound();
            }

            return View(cClaveprodstcc);
        }

        // GET: CClaveprodstccs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CClaveprodstccs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdclaveStcc,Clave,Descripcion,Fivigencia,Ffvigencia")] CClaveprodstcc cClaveprodstcc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cClaveprodstcc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cClaveprodstcc);
        }

        // GET: CClaveprodstccs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CClaveprodstccs == null)
            {
                return NotFound();
            }

            var cClaveprodstcc = await _context.CClaveprodstccs.FindAsync(id);
            if (cClaveprodstcc == null)
            {
                return NotFound();
            }
            return View(cClaveprodstcc);
        }

        // POST: CClaveprodstccs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdclaveStcc,Clave,Descripcion,Fivigencia,Ffvigencia")] CClaveprodstcc cClaveprodstcc)
        {
            if (id != cClaveprodstcc.IdclaveStcc)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cClaveprodstcc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CClaveprodstccExists(cClaveprodstcc.IdclaveStcc))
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
            return View(cClaveprodstcc);
        }

        // GET: CClaveprodstccs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CClaveprodstccs == null)
            {
                return NotFound();
            }

            var cClaveprodstcc = await _context.CClaveprodstccs
                .FirstOrDefaultAsync(m => m.IdclaveStcc == id);
            if (cClaveprodstcc == null)
            {
                return NotFound();
            }

            return View(cClaveprodstcc);
        }

        // POST: CClaveprodstccs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CClaveprodstccs == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CClaveprodstccs'  is null.");
            }
            var cClaveprodstcc = await _context.CClaveprodstccs.FindAsync(id);
            if (cClaveprodstcc != null)
            {
                _context.CClaveprodstccs.Remove(cClaveprodstcc);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CClaveprodstccExists(int id)
        {
          return (_context.CClaveprodstccs?.Any(e => e.IdclaveStcc == id)).GetValueOrDefault();
        }
    }
}
