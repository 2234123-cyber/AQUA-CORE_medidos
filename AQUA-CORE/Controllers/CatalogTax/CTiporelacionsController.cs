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
    public class CTiporelacionsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CTiporelacion> listOfRel = new();

        public CTiporelacionsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CTiporelacions
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfRel = _context.CTiporelacions.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var rel = listOfRel.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTiporelacions.OrderBy(e => e.IdtipoRelacion).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(rel);
            //Paginación
        }

        // GET: CTiporelacions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTiporelacions == null)
            {
                return NotFound();
            }

            var cTiporelacion = await _context.CTiporelacions
                .FirstOrDefaultAsync(m => m.IdtipoRelacion == id);
            if (cTiporelacion == null)
            {
                return NotFound();
            }

            return View(cTiporelacion);
        }

        // GET: CTiporelacions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTiporelacions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoRelacion,ClaveTipoRelacion,Descripcion")] CTiporelacion cTiporelacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTiporelacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTiporelacion);
        }

        // GET: CTiporelacions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTiporelacions == null)
            {
                return NotFound();
            }

            var cTiporelacion = await _context.CTiporelacions.FindAsync(id);
            if (cTiporelacion == null)
            {
                return NotFound();
            }
            return View(cTiporelacion);
        }

        // POST: CTiporelacions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoRelacion,ClaveTipoRelacion,Descripcion")] CTiporelacion cTiporelacion)
        {
            if (id != cTiporelacion.IdtipoRelacion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTiporelacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTiporelacionExists(cTiporelacion.IdtipoRelacion))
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
            return View(cTiporelacion);
        }

        // GET: CTiporelacions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTiporelacions == null)
            {
                return NotFound();
            }

            var cTiporelacion = await _context.CTiporelacions
                .FirstOrDefaultAsync(m => m.IdtipoRelacion == id);
            if (cTiporelacion == null)
            {
                return NotFound();
            }

            return View(cTiporelacion);
        }

        // POST: CTiporelacions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTiporelacions == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTiporelacions'  is null.");
            }
            var cTiporelacion = await _context.CTiporelacions.FindAsync(id);
            if (cTiporelacion != null)
            {
                _context.CTiporelacions.Remove(cTiporelacion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTiporelacionExists(int id)
        {
            return (_context.CTiporelacions?.Any(e => e.IdtipoRelacion == id)).GetValueOrDefault();
        }
    }
}
