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
    public class CConfigmaritimasController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CConfigmaritimasController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CConfigmaritimas

        List<CConfigmaritima> listOfSea;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfSea = _context.CConfigmaritimas.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var sea = listOfSea.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CConfigmaritimas.OrderBy(e => e.Idcmaritima).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(sea);
            //Paginación
        }

        // GET: CConfigmaritimas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CConfigmaritimas == null)
            {
                return NotFound();
            }

            var cConfigmaritima = await _context.CConfigmaritimas
                .FirstOrDefaultAsync(m => m.Idcmaritima == id);
            if (cConfigmaritima == null)
            {
                return NotFound();
            }

            return View(cConfigmaritima);
        }

        // GET: CConfigmaritimas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CConfigmaritimas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idcmaritima,Clave,Descripcion,Fivigencia,Ffvigencia")] CConfigmaritima cConfigmaritima)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cConfigmaritima);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cConfigmaritima);
        }

        // GET: CConfigmaritimas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CConfigmaritimas == null)
            {
                return NotFound();
            }

            var cConfigmaritima = await _context.CConfigmaritimas.FindAsync(id);
            if (cConfigmaritima == null)
            {
                return NotFound();
            }
            return View(cConfigmaritima);
        }

        // POST: CConfigmaritimas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idcmaritima,Clave,Descripcion,Fivigencia,Ffvigencia")] CConfigmaritima cConfigmaritima)
        {
            if (id != cConfigmaritima.Idcmaritima)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cConfigmaritima);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CConfigmaritimaExists(cConfigmaritima.Idcmaritima))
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
            return View(cConfigmaritima);
        }

        // GET: CConfigmaritimas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CConfigmaritimas == null)
            {
                return NotFound();
            }

            var cConfigmaritima = await _context.CConfigmaritimas
                .FirstOrDefaultAsync(m => m.Idcmaritima == id);
            if (cConfigmaritima == null)
            {
                return NotFound();
            }

            return View(cConfigmaritima);
        }

        // POST: CConfigmaritimas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CConfigmaritimas == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CConfigmaritimas'  is null.");
            }
            var cConfigmaritima = await _context.CConfigmaritimas.FindAsync(id);
            if (cConfigmaritima != null)
            {
                _context.CConfigmaritimas.Remove(cConfigmaritima);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CConfigmaritimaExists(int id)
        {
          return (_context.CConfigmaritimas?.Any(e => e.Idcmaritima == id)).GetValueOrDefault();
        }
    }
}
