using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.CatalogServiceOrders
{
    public class CFuentesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CFuentesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CFuentes
        public async Task<IActionResult> Index()
        {
              return _context.CFuentes != null ? 
                          View(await _context.CFuentes.ToListAsync()) :
                          Problem("Entity set 'DbA8c8a1Aquan6Context.CFuentes'  is null.");
        }

        // GET: CFuentes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CFuentes == null)
            {
                return NotFound();
            }

            var cFuente = await _context.CFuentes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cFuente == null)
            {
                return NotFound();
            }

            return View(cFuente);
        }

        // GET: CFuentes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CFuentes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre")] CFuente cFuente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cFuente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cFuente);
        }

        // GET: CFuentes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CFuentes == null)
            {
                return NotFound();
            }

            var cFuente = await _context.CFuentes.FindAsync(id);
            if (cFuente == null)
            {
                return NotFound();
            }
            return View(cFuente);
        }

        // POST: CFuentes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre")] CFuente cFuente)
        {
            if (id != cFuente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cFuente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CFuenteExists(cFuente.Id))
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
            return View(cFuente);
        }

        // GET: CFuentes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CFuentes == null)
            {
                return NotFound();
            }

            var cFuente = await _context.CFuentes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cFuente == null)
            {
                return NotFound();
            }

            return View(cFuente);
        }

        // POST: CFuentes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CFuentes == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CFuentes'  is null.");
            }
            var cFuente = await _context.CFuentes.FindAsync(id);
            if (cFuente != null)
            {
                _context.CFuentes.Remove(cFuente);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CFuenteExists(int id)
        {
          return (_context.CFuentes?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
