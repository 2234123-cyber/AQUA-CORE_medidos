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
    public class CContenedorsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CContenedorsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CContenedors
        public async Task<IActionResult> Index()
        {
              return _context.CContenedors != null ? 
                          View(await _context.CContenedors.ToListAsync()) :
                          Problem("Entity set 'DbA8c8a1Aquan6Context.CContenedors'  is null.");
        }

        // GET: CContenedors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CContenedors == null)
            {
                return NotFound();
            }

            var cContenedor = await _context.CContenedors
                .FirstOrDefaultAsync(m => m.Idcontenedor == id);
            if (cContenedor == null)
            {
                return NotFound();
            }

            return View(cContenedor);
        }

        // GET: CContenedors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CContenedors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idcontenedor,CColonia,CCodigoPostal,NomAsentamiento,Fivigencia,Ffvigencia")] CContenedor cContenedor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cContenedor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cContenedor);
        }

        // GET: CContenedors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CContenedors == null)
            {
                return NotFound();
            }

            var cContenedor = await _context.CContenedors.FindAsync(id);
            if (cContenedor == null)
            {
                return NotFound();
            }
            return View(cContenedor);
        }

        // POST: CContenedors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idcontenedor,CColonia,CCodigoPostal,NomAsentamiento,Fivigencia,Ffvigencia")] CContenedor cContenedor)
        {
            if (id != cContenedor.Idcontenedor)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cContenedor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CContenedorExists(cContenedor.Idcontenedor))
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
            return View(cContenedor);
        }

        // GET: CContenedors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CContenedors == null)
            {
                return NotFound();
            }

            var cContenedor = await _context.CContenedors
                .FirstOrDefaultAsync(m => m.Idcontenedor == id);
            if (cContenedor == null)
            {
                return NotFound();
            }

            return View(cContenedor);
        }

        // POST: CContenedors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CContenedors == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CContenedors'  is null.");
            }
            var cContenedor = await _context.CContenedors.FindAsync(id);
            if (cContenedor != null)
            {
                _context.CContenedors.Remove(cContenedor);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CContenedorExists(int id)
        {
          return (_context.CContenedors?.Any(e => e.Idcontenedor == id)).GetValueOrDefault();
        }
    }
}
