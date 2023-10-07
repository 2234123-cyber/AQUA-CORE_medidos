using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;
using Rotativa.AspNetCore;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CPeriocidadpagoController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CPeriocidadpagoController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CPeriocidadpago
        public async Task<IActionResult> Index()
        {
            return _context.CPeriocidadpagos != null ?
                        View(await _context.CPeriocidadpagos.ToListAsync()) :
                        Problem("Entity set 'DbA8c8a1Aquan6Context.CPeriocidadpagos'  is null.");
        }
        public async Task<IActionResult> Imprimir()
        {
            // var calle = _dbCcalle.CCalles.ToList();
            // return View(calle);
            return new ViewAsPdf("Imprimir", _context.CPeriocidadpagos.ToList())
            {

            };
        }

        // GET: CPeriocidadpago/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CPeriocidadpagos == null)
            {
                return NotFound();
            }

            var cPeriocidadpago = await _context.CPeriocidadpagos
                .FirstOrDefaultAsync(m => m.IdperiocidadPago == id);
            if (cPeriocidadpago == null)
            {
                return NotFound();
            }

            return View(cPeriocidadpago);
        }

        // GET: CPeriocidadpago/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CPeriocidadpago/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdperiocidadPago,ClavePeriocidad,Descripcion")] CPeriocidadpago cPeriocidadpago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cPeriocidadpago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cPeriocidadpago);
        }

        // GET: CPeriocidadpago/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CPeriocidadpagos == null)
            {
                return NotFound();
            }

            var cPeriocidadpago = await _context.CPeriocidadpagos.FindAsync(id);
            if (cPeriocidadpago == null)
            {
                return NotFound();
            }
            return View(cPeriocidadpago);
        }

        // POST: CPeriocidadpago/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdperiocidadPago,ClavePeriocidad,Descripcion")] CPeriocidadpago cPeriocidadpago)
        {
            if (id != cPeriocidadpago.IdperiocidadPago)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cPeriocidadpago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CPeriocidadpagoExists(cPeriocidadpago.IdperiocidadPago))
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
            return View(cPeriocidadpago);
        }

        // GET: CPeriocidadpago/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CPeriocidadpagos == null)
            {
                return NotFound();
            }

            var cPeriocidadpago = await _context.CPeriocidadpagos
                .FirstOrDefaultAsync(m => m.IdperiocidadPago == id);
            if (cPeriocidadpago == null)
            {
                return NotFound();
            }

            return View(cPeriocidadpago);
        }

        // POST: CPeriocidadpago/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CPeriocidadpagos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CPeriocidadpagos'  is null.");
            }
            var cPeriocidadpago = await _context.CPeriocidadpagos.FindAsync(id);
            if (cPeriocidadpago != null)
            {
                _context.CPeriocidadpagos.Remove(cPeriocidadpago);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CPeriocidadpagoExists(int id)
        {
          return (_context.CPeriocidadpagos?.Any(e => e.IdperiocidadPago == id)).GetValueOrDefault();
        }
    }
}
