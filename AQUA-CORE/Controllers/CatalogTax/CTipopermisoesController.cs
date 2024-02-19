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
    public class CTipopermisoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipopermisoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CTipopermisoes
        List<CTipopermiso> listOfPerm;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfPerm = _context.CTipopermisos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var perm = listOfPerm.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipopermisos.OrderBy(e => e.IdtipoPermiso).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(perm);
            //Paginación
        }

        // GET: CTipopermisoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipopermisos == null)
            {
                return NotFound();
            }

            var cTipopermiso = await _context.CTipopermisos
                .FirstOrDefaultAsync(m => m.IdtipoPermiso == id);
            if (cTipopermiso == null)
            {
                return NotFound();
            }

            return View(cTipopermiso);
        }

        // GET: CTipopermisoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipopermisoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoPermiso,Clave,Descripcion,ClaveT,Fivigencia,Ffvigencia")] CTipopermiso cTipopermiso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipopermiso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipopermiso);
        }

        // GET: CTipopermisoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipopermisos == null)
            {
                return NotFound();
            }

            var cTipopermiso = await _context.CTipopermisos.FindAsync(id);
            if (cTipopermiso == null)
            {
                return NotFound();
            }
            return View(cTipopermiso);
        }

        // POST: CTipopermisoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoPermiso,Clave,Descripcion,ClaveT,Fivigencia,Ffvigencia")] CTipopermiso cTipopermiso)
        {
            if (id != cTipopermiso.IdtipoPermiso)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipopermiso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipopermisoExists(cTipopermiso.IdtipoPermiso))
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
            return View(cTipopermiso);
        }

        // GET: CTipopermisoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipopermisos == null)
            {
                return NotFound();
            }

            var cTipopermiso = await _context.CTipopermisos
                .FirstOrDefaultAsync(m => m.IdtipoPermiso == id);
            if (cTipopermiso == null)
            {
                return NotFound();
            }

            return View(cTipopermiso);
        }

        // POST: CTipopermisoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipopermisos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipopermisos'  is null.");
            }
            var cTipopermiso = await _context.CTipopermisos.FindAsync(id);
            if (cTipopermiso != null)
            {
                _context.CTipopermisos.Remove(cTipopermiso);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipopermisoExists(int id)
        {
            return (_context.CTipopermisos?.Any(e => e.IdtipoPermiso == id)).GetValueOrDefault();
        }
    }
}
