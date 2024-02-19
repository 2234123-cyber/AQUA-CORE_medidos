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
    public class CTipopercepcionsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipopercepcionsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CTipopercepcions
        List<CTipopercepcion> listOfPer;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfPer = _context.CTipopercepcions.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var per = listOfPer.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipopercepcions.OrderBy(e => e.Id).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(per);
            //Paginación
        }

        // GET: CTipopercepcions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipopercepcions == null)
            {
                return NotFound();
            }

            var cTipopercepcion = await _context.CTipopercepcions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cTipopercepcion == null)
            {
                return NotFound();
            }

            return View(cTipopercepcion);
        }

        // GET: CTipopercepcions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipopercepcions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CTipoPercepcion1,Descripcion,Id")] CTipopercepcion cTipopercepcion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipopercepcion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipopercepcion);
        }

        // GET: CTipopercepcions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipopercepcions == null)
            {
                return NotFound();
            }

            var cTipopercepcion = await _context.CTipopercepcions.FindAsync(id);
            if (cTipopercepcion == null)
            {
                return NotFound();
            }
            return View(cTipopercepcion);
        }

        // POST: CTipopercepcions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CTipoPercepcion1,Descripcion,Id")] CTipopercepcion cTipopercepcion)
        {
            if (id != cTipopercepcion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipopercepcion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipopercepcionExists(cTipopercepcion.Id))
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
            return View(cTipopercepcion);
        }

        // GET: CTipopercepcions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipopercepcions == null)
            {
                return NotFound();
            }

            var cTipopercepcion = await _context.CTipopercepcions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cTipopercepcion == null)
            {
                return NotFound();
            }

            return View(cTipopercepcion);
        }

        // POST: CTipopercepcions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipopercepcions == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipopercepcions'  is null.");
            }
            var cTipopercepcion = await _context.CTipopercepcions.FindAsync(id);
            if (cTipopercepcion != null)
            {
                _context.CTipopercepcions.Remove(cTipopercepcion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipopercepcionExists(int id)
        {
            return (_context.CTipopercepcions?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
