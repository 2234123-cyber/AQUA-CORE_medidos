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
    public class CConfigautotransportesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CConfigautotransportesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CConfigautotransportes
        public async Task<IActionResult> Index()
        {
              return _context.CConfigautotransportes != null ? 
                          View(await _context.CConfigautotransportes.ToListAsync()) :
                          Problem("Entity set 'DbA8c8a1Aquan6Context.CConfigautotransportes'  is null.");
        }

        // GET: CConfigautotransportes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CConfigautotransportes == null)
            {
                return NotFound();
            }

            var cConfigautotransporte = await _context.CConfigautotransportes
                .FirstOrDefaultAsync(m => m.IdconfAutoT == id);
            if (cConfigautotransporte == null)
            {
                return NotFound();
            }

            return View(cConfigautotransporte);
        }

        // GET: CConfigautotransportes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CConfigautotransportes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdconfAutoT,ClaveNom,Descripcion,NoEjes,NoLlantas,FechaIn,FechaFin")] CConfigautotransporte cConfigautotransporte)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cConfigautotransporte);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cConfigautotransporte);
        }

        // GET: CConfigautotransportes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CConfigautotransportes == null)
            {
                return NotFound();
            }

            var cConfigautotransporte = await _context.CConfigautotransportes.FindAsync(id);
            if (cConfigautotransporte == null)
            {
                return NotFound();
            }
            return View(cConfigautotransporte);
        }

        // POST: CConfigautotransportes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdconfAutoT,ClaveNom,Descripcion,NoEjes,NoLlantas,FechaIn,FechaFin")] CConfigautotransporte cConfigautotransporte)
        {
            if (id != cConfigautotransporte.IdconfAutoT)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cConfigautotransporte);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CConfigautotransporteExists(cConfigautotransporte.IdconfAutoT))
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
            return View(cConfigautotransporte);
        }

        // GET: CConfigautotransportes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CConfigautotransportes == null)
            {
                return NotFound();
            }

            var cConfigautotransporte = await _context.CConfigautotransportes
                .FirstOrDefaultAsync(m => m.IdconfAutoT == id);
            if (cConfigautotransporte == null)
            {
                return NotFound();
            }

            return View(cConfigautotransporte);
        }

        // POST: CConfigautotransportes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CConfigautotransportes == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CConfigautotransportes'  is null.");
            }
            var cConfigautotransporte = await _context.CConfigautotransportes.FindAsync(id);
            if (cConfigautotransporte != null)
            {
                _context.CConfigautotransportes.Remove(cConfigautotransporte);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CConfigautotransporteExists(int id)
        {
          return (_context.CConfigautotransportes?.Any(e => e.IdconfAutoT == id)).GetValueOrDefault();
        }
    }
}
