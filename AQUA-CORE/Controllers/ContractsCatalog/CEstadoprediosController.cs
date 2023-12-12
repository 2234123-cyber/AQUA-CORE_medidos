using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.ContractsCatalog
{
    public class CEstadoprediosController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CEstadoprediosController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CEstadopredios
        List<CEstadopredio> listEstPr;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listEstPr = _context.CEstadopredios.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var estPr = listEstPr.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CEstadopredios.OrderBy(e => e.IdEstadoPredio).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(estPr);
            //Paginación
        }

        // GET: CEstadopredios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CEstadopredios == null)
            {
                return NotFound();
            }

            var cEstadopredio = await _context.CEstadopredios
                .FirstOrDefaultAsync(m => m.IdEstadoPredio == id);
            if (cEstadopredio == null)
            {
                return NotFound();
            }

            return View(cEstadopredio);
        }

        // GET: CEstadopredios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CEstadopredios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdEstadoPredio,Descripcion")] CEstadopredio cEstadopredio)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cEstadopredio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cEstadopredio);
        }

        // GET: CEstadopredios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CEstadopredios == null)
            {
                return NotFound();
            }

            var cEstadopredio = await _context.CEstadopredios.FindAsync(id);
            if (cEstadopredio == null)
            {
                return NotFound();
            }
            return View(cEstadopredio);
        }

        // POST: CEstadopredios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdEstadoPredio,Descripcion")] CEstadopredio cEstadopredio)
        {
            if (id != cEstadopredio.IdEstadoPredio)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cEstadopredio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CEstadopredioExists(cEstadopredio.IdEstadoPredio))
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
            return View(cEstadopredio);
        }

        // GET: CEstadopredios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CEstadopredios == null)
            {
                return NotFound();
            }

            var cEstadopredio = await _context.CEstadopredios
                .FirstOrDefaultAsync(m => m.IdEstadoPredio == id);
            if (cEstadopredio == null)
            {
                return NotFound();
            }

            return View(cEstadopredio);
        }

        // POST: CEstadopredios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CEstadopredios == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CEstadopredios'  is null.");
            }
            var cEstadopredio = await _context.CEstadopredios.FindAsync(id);
            if (cEstadopredio != null)
            {
                _context.CEstadopredios.Remove(cEstadopredio);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CEstadopredioExists(int id)
        {
          return (_context.CEstadopredios?.Any(e => e.IdEstadoPredio == id)).GetValueOrDefault();
        }
    }
}
