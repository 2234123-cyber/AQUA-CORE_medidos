using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CSubtiporemsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CSubtiporemsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CSubtiporem> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CSubtiporems.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CSubtiporems.OrderBy(e => e.Idtremolque).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CSubtiporems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CSubtiporems == null)
            {
                return NotFound();
            }

            var cSubtiporem = await _context.CSubtiporems
                .FirstOrDefaultAsync(m => m.Idtremolque == id);
            if (cSubtiporem == null)
            {
                return NotFound();
            }

            return View(cSubtiporem);
        }

        // GET: CSubtiporems/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CSubtiporems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idtremolque,ClaveTipoRemolque,RemoSemi,Fivigencia,Ffvigencia")] CSubtiporem cSubtiporem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cSubtiporem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cSubtiporem);
        }

        // GET: CSubtiporems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CSubtiporems == null)
            {
                return NotFound();
            }

            var cSubtiporem = await _context.CSubtiporems.FindAsync(id);
            if (cSubtiporem == null)
            {
                return NotFound();
            }
            return View(cSubtiporem);
        }

        // POST: CSubtiporems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idtremolque,ClaveTipoRemolque,RemoSemi,Fivigencia,Ffvigencia")] CSubtiporem cSubtiporem)
        {
            if (id != cSubtiporem.Idtremolque)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cSubtiporem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CSubtiporemExists(cSubtiporem.Idtremolque))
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
            return View(cSubtiporem);
        }

        // GET: CSubtiporems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CSubtiporems == null)
            {
                return NotFound();
            }

            var cSubtiporem = await _context.CSubtiporems
                .FirstOrDefaultAsync(m => m.Idtremolque == id);
            if (cSubtiporem == null)
            {
                return NotFound();
            }

            return View(cSubtiporem);
        }

        // POST: CSubtiporems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CSubtiporems == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CSubtiporems'  is null.");
            }
            var cSubtiporem = await _context.CSubtiporems.FindAsync(id);
            if (cSubtiporem != null)
            {
                _context.CSubtiporems.Remove(cSubtiporem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CSubtiporemExists(int id)
        {
            return (_context.CSubtiporems?.Any(e => e.Idtremolque == id)).GetValueOrDefault();
        }
    }
}
