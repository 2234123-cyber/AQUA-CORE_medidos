using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.ReadingsCatalog
{
    public class CBrigadumsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CBrigadumsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CBrigadums
        List<CBrigadum> listBri;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listBri = _context.CBrigada.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var bri = listBri.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CBrigada.OrderBy(e => e.Id).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(bri);
            //Paginación
        }

        // GET: CBrigadums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CBrigada == null)
            {
                return NotFound();
            }

            var cBrigadum = await _context.CBrigada
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cBrigadum == null)
            {
                return NotFound();
            }

            return View(cBrigadum);
        }

        // GET: CBrigadums/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CBrigadums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Telefono")] CBrigadum cBrigadum)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cBrigadum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cBrigadum);
        }

        // GET: CBrigadums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CBrigada == null)
            {
                return NotFound();
            }

            var cBrigadum = await _context.CBrigada.FindAsync(id);
            if (cBrigadum == null)
            {
                return NotFound();
            }
            return View(cBrigadum);
        }

        // POST: CBrigadums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Telefono")] CBrigadum cBrigadum)
        {
            if (id != cBrigadum.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cBrigadum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CBrigadumExists(cBrigadum.Id))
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
            return View(cBrigadum);
        }

        // GET: CBrigadums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CBrigada == null)
            {
                return NotFound();
            }

            var cBrigadum = await _context.CBrigada
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cBrigadum == null)
            {
                return NotFound();
            }

            return View(cBrigadum);
        }

        // POST: CBrigadums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CBrigada == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CBrigada'  is null.");
            }
            var cBrigadum = await _context.CBrigada.FindAsync(id);
            if (cBrigadum != null)
            {
                _context.CBrigada.Remove(cBrigadum);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CBrigadumExists(int id)
        {
          return (_context.CBrigada?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
