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
    public class CUsocfdisController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CUsocfdisController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CUsocfdis
        List<CUsocfdi> listUseC;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listUseC = _context.CUsocfdis.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var useC = listUseC.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CUsocfdis.OrderBy(e => e.IdusoCfdi).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(useC);
            //Paginación
        }

        // GET: CUsocfdis/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CUsocfdis == null)
            {
                return NotFound();
            }

            var cUsocfdi = await _context.CUsocfdis
                .FirstOrDefaultAsync(m => m.IdusoCfdi == id);
            if (cUsocfdi == null)
            {
                return NotFound();
            }

            return View(cUsocfdi);
        }

        // GET: CUsocfdis/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CUsocfdis/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdusoCfdi,ClaveCfdi,Descripcion")] CUsocfdi cUsocfdi)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cUsocfdi);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cUsocfdi);
        }

        // GET: CUsocfdis/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CUsocfdis == null)
            {
                return NotFound();
            }

            var cUsocfdi = await _context.CUsocfdis.FindAsync(id);
            if (cUsocfdi == null)
            {
                return NotFound();
            }
            return View(cUsocfdi);
        }

        // POST: CUsocfdis/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdusoCfdi,ClaveCfdi,Descripcion")] CUsocfdi cUsocfdi)
        {
            if (id != cUsocfdi.IdusoCfdi)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cUsocfdi);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CUsocfdiExists(cUsocfdi.IdusoCfdi))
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
            return View(cUsocfdi);
        }

        // GET: CUsocfdis/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CUsocfdis == null)
            {
                return NotFound();
            }

            var cUsocfdi = await _context.CUsocfdis
                .FirstOrDefaultAsync(m => m.IdusoCfdi == id);
            if (cUsocfdi == null)
            {
                return NotFound();
            }

            return View(cUsocfdi);
        }

        // POST: CUsocfdis/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CUsocfdis == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CUsocfdis'  is null.");
            }
            var cUsocfdi = await _context.CUsocfdis.FindAsync(id);
            if (cUsocfdi != null)
            {
                _context.CUsocfdis.Remove(cUsocfdi);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CUsocfdiExists(int id)
        {
          return (_context.CUsocfdis?.Any(e => e.IdusoCfdi == id)).GetValueOrDefault();
        }
    }
}
