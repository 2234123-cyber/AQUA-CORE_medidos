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
    public class CClaveunidadsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CClaveunidadsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CClaveunidads
        List<CClaveunidad> listClavUni;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listClavUni = _context.CClaveunidads.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var ClavU = listClavUni.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CClaveunidads.OrderBy(e => e.IdclaveUnidad).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(ClavU);
            //Paginación
        }

        // GET: CClaveunidads/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CClaveunidads == null)
            {
                return NotFound();
            }

            var cClaveunidad = await _context.CClaveunidads
                .FirstOrDefaultAsync(m => m.IdclaveUnidad == id);
            if (cClaveunidad == null)
            {
                return NotFound();
            }

            return View(cClaveunidad);
        }

        // GET: CClaveunidads/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CClaveunidads/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdclaveUnidad,ClaveUnidad,Nombre")] CClaveunidad cClaveunidad)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cClaveunidad);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cClaveunidad);
        }

        // GET: CClaveunidads/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CClaveunidads == null)
            {
                return NotFound();
            }

            var cClaveunidad = await _context.CClaveunidads.FindAsync(id);
            if (cClaveunidad == null)
            {
                return NotFound();
            }
            return View(cClaveunidad);
        }

        // POST: CClaveunidads/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdclaveUnidad,ClaveUnidad,Nombre")] CClaveunidad cClaveunidad)
        {
            if (id != cClaveunidad.IdclaveUnidad)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cClaveunidad);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CClaveunidadExists(cClaveunidad.IdclaveUnidad))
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
            return View(cClaveunidad);
        }

        // GET: CClaveunidads/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CClaveunidads == null)
            {
                return NotFound();
            }

            var cClaveunidad = await _context.CClaveunidads
                .FirstOrDefaultAsync(m => m.IdclaveUnidad == id);
            if (cClaveunidad == null)
            {
                return NotFound();
            }

            return View(cClaveunidad);
        }

        // POST: CClaveunidads/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CClaveunidads == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CClaveunidads'  is null.");
            }
            var cClaveunidad = await _context.CClaveunidads.FindAsync(id);
            if (cClaveunidad != null)
            {
                _context.CClaveunidads.Remove(cClaveunidad);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CClaveunidadExists(int id)
        {
          return (_context.CClaveunidads?.Any(e => e.IdclaveUnidad == id)).GetValueOrDefault();
        }
    }
}
