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
    public class CMarcasmedidorsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CMarcasmedidorsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CMarcasmedidors
        List<CMarcasmedidor> listMed;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listMed = _context.CMarcasmedidors.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var med = listMed.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CMarcasmedidors.OrderBy(e => e.IdMarcaMedidor).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(med);
            //Paginación
        }

        // GET: CMarcasmedidors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CMarcasmedidors == null)
            {
                return NotFound();
            }

            var cMarcasmedidor = await _context.CMarcasmedidors
                .FirstOrDefaultAsync(m => m.IdMarcaMedidor == id);
            if (cMarcasmedidor == null)
            {
                return NotFound();
            }

            return View(cMarcasmedidor);
        }

        // GET: CMarcasmedidors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CMarcasmedidors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMarcaMedidor,IdMarca,Descripcion,Digitos")] CMarcasmedidor cMarcasmedidor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cMarcasmedidor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cMarcasmedidor);
        }

        // GET: CMarcasmedidors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CMarcasmedidors == null)
            {
                return NotFound();
            }

            var cMarcasmedidor = await _context.CMarcasmedidors.FindAsync(id);
            if (cMarcasmedidor == null)
            {
                return NotFound();
            }
            return View(cMarcasmedidor);
        }

        // POST: CMarcasmedidors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMarcaMedidor,IdMarca,Descripcion,Digitos")] CMarcasmedidor cMarcasmedidor)
        {
            if (id != cMarcasmedidor.IdMarcaMedidor)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cMarcasmedidor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CMarcasmedidorExists(cMarcasmedidor.IdMarcaMedidor))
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
            return View(cMarcasmedidor);
        }

        // GET: CMarcasmedidors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CMarcasmedidors == null)
            {
                return NotFound();
            }

            var cMarcasmedidor = await _context.CMarcasmedidors
                .FirstOrDefaultAsync(m => m.IdMarcaMedidor == id);
            if (cMarcasmedidor == null)
            {
                return NotFound();
            }

            return View(cMarcasmedidor);
        }

        // POST: CMarcasmedidors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CMarcasmedidors == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CMarcasmedidors'  is null.");
            }
            var cMarcasmedidor = await _context.CMarcasmedidors.FindAsync(id);
            if (cMarcasmedidor != null)
            {
                _context.CMarcasmedidors.Remove(cMarcasmedidor);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CMarcasmedidorExists(int id)
        {
          return (_context.CMarcasmedidors?.Any(e => e.IdMarcaMedidor == id)).GetValueOrDefault();
        }
    }
}
