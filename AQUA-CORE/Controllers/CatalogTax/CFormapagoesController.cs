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
    public class CFormapagoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CFormapagoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CFormapagoes
        public async Task<IActionResult> Index()
        {
            return _context.CFormapagos != null ?
                        View(await _context.CFormapagos.ToListAsync()) :
                        Problem("Entity set 'DbA8c8a1Aquan6Context.CFormapagos'  is null.");
        }
        public async Task<IActionResult> Imprimir()
        {
            // var calle = _dbCcalle.CCalles.ToList();
            // return View(calle);
            return new ViewAsPdf("Imprimir",_context.CFormapagos.ToList())
            {

            };
        }

        // GET: CFormapagoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CFormapagos == null)
            {
                return NotFound();
            }

            var cFormapago = await _context.CFormapagos
                .FirstOrDefaultAsync(m => m.IdformaPago == id);
            if (cFormapago == null)
            {
                return NotFound();
            }

            return View(cFormapago);
        }

        // GET: CFormapagoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CFormapagoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdformaPago,ClaveFormaPago,Descripcion")] CFormapago cFormapago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cFormapago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cFormapago);
        }

        // GET: CFormapagoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CFormapagos == null)
            {
                return NotFound();
            }

            var cFormapago = await _context.CFormapagos.FindAsync(id);
            if (cFormapago == null)
            {
                return NotFound();
            }
            return View(cFormapago);
        }

        // POST: CFormapagoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdformaPago,ClaveFormaPago,Descripcion")] CFormapago cFormapago)
        {
            if (id != cFormapago.IdformaPago)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cFormapago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CFormapagoExists(cFormapago.IdformaPago))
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
            return View(cFormapago);
        }

        // GET: CFormapagoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CFormapagos == null)
            {
                return NotFound();
            }

            var cFormapago = await _context.CFormapagos
                .FirstOrDefaultAsync(m => m.IdformaPago == id);
            if (cFormapago == null)
            {
                return NotFound();
            }

            return View(cFormapago);
        }

        // POST: CFormapagoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CFormapagos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CFormapagos'  is null.");
            }
            var cFormapago = await _context.CFormapagos.FindAsync(id);
            if (cFormapago != null)
            {
                _context.CFormapagos.Remove(cFormapago);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CFormapagoExists(int id)
        {
            return (_context.CFormapagos?.Any(e => e.IdformaPago == id)).GetValueOrDefault();
        }
    }
}
