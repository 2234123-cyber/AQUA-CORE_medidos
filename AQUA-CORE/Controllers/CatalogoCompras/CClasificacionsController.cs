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
    public class CClasificacionsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CClasificacionsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CClasificacions
        public async Task<IActionResult> Index()
        {
              return _context.CClasificacions != null ? 
                          View(await _context.CClasificacions.ToListAsync()) :
                          Problem("Entity set 'DbA8c8a1Aquan6Context.CClasificacions'  is null.");
        }

        // GET: CClasificacions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CClasificacions == null)
            {
                return NotFound();
            }

            var cClasificacion = await _context.CClasificacions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cClasificacion == null)
            {
                return NotFound();
            }

            return View(cClasificacion);
        }

        // GET: CClasificacions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CClasificacions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Descripcion")] CClasificacion cClasificacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cClasificacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cClasificacion);
        }

        // GET: CClasificacions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CClasificacions == null)
            {
                return NotFound();
            }

            var cClasificacion = await _context.CClasificacions.FindAsync(id);
            if (cClasificacion == null)
            {
                return NotFound();
            }
            return View(cClasificacion);
        }

        // POST: CClasificacions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Descripcion")] CClasificacion cClasificacion)
        {
            if (id != cClasificacion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cClasificacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CClasificacionExists(cClasificacion.Id))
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
            return View(cClasificacion);
        }

        // GET: CClasificacions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CClasificacions == null)
            {
                return NotFound();
            }

            var cClasificacion = await _context.CClasificacions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cClasificacion == null)
            {
                return NotFound();
            }

            return View(cClasificacion);
        }

        // POST: CClasificacions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CClasificacions == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CClasificacions'  is null.");
            }
            var cClasificacion = await _context.CClasificacions.FindAsync(id);
            if (cClasificacion != null)
            {
                _context.CClasificacions.Remove(cClasificacion);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CClasificacionExists(int id)
        {
          return (_context.CClasificacions?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
