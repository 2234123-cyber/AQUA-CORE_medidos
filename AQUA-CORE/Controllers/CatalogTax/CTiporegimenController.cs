using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTiporegimenController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTiporegimenController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CTiporegimen
        List<CTiporegiman> listOfTReg;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfTReg = _context.CTiporegimen.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var treg = listOfTReg.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTiporegimen.OrderBy(e => e.IdtipoRegimen).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(treg);
            //Paginación
        }

        // GET: CTiporegimen/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTiporegimen == null)
            {
                return NotFound();
            }

            var cTiporegiman = await _context.CTiporegimen
                .FirstOrDefaultAsync(m => m.IdtipoRegimen == id);
            if (cTiporegiman == null)
            {
                return NotFound();
            }

            return View(cTiporegiman);
        }

        // GET: CTiporegimen/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTiporegimen/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoRegimen,ClaveTipoComprobante,Descripcion")] CTiporegiman cTiporegiman)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTiporegiman);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTiporegiman);
        }

        // GET: CTiporegimen/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTiporegimen == null)
            {
                return NotFound();
            }

            var cTiporegiman = await _context.CTiporegimen.FindAsync(id);
            if (cTiporegiman == null)
            {
                return NotFound();
            }
            return View(cTiporegiman);
        }

        // POST: CTiporegimen/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoRegimen,ClaveTipoComprobante,Descripcion")] CTiporegiman cTiporegiman)
        {
            if (id != cTiporegiman.IdtipoRegimen)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTiporegiman);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTiporegimanExists(cTiporegiman.IdtipoRegimen))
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
            return View(cTiporegiman);
        }

        // GET: CTiporegimen/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTiporegimen == null)
            {
                return NotFound();
            }

            var cTiporegiman = await _context.CTiporegimen
                .FirstOrDefaultAsync(m => m.IdtipoRegimen == id);
            if (cTiporegiman == null)
            {
                return NotFound();
            }

            return View(cTiporegiman);
        }

        // POST: CTiporegimen/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTiporegimen == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTiporegimen'  is null.");
            }
            var cTiporegiman = await _context.CTiporegimen.FindAsync(id);
            if (cTiporegiman != null)
            {
                _context.CTiporegimen.Remove(cTiporegiman);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTiporegimanExists(int id)
        {
            return (_context.CTiporegimen?.Any(e => e.IdtipoRegimen == id)).GetValueOrDefault();
        }
    }
}
