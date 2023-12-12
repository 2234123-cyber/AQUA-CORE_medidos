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
    public class CCvetransportesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CCvetransportesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CCvetransportes
        List<CCvetransporte> listVeTrans;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listVeTrans = _context.CCvetransportes.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var VeTrans = listVeTrans.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CCvetransportes.OrderBy(e => e.Idcve).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(VeTrans);
            //Paginación
        }

        // GET: CCvetransportes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CCvetransportes == null)
            {
                return NotFound();
            }

            var cCvetransporte = await _context.CCvetransportes
                .FirstOrDefaultAsync(m => m.Idcve == id);
            if (cCvetransporte == null)
            {
                return NotFound();
            }

            return View(cCvetransporte);
        }

        // GET: CCvetransportes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CCvetransportes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idcve,Clave,Descripcion,Fivigencia,Ffvigencia,Version,Revision,Fpublicacion")] CCvetransporte cCvetransporte)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cCvetransporte);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cCvetransporte);
        }

        // GET: CCvetransportes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CCvetransportes == null)
            {
                return NotFound();
            }

            var cCvetransporte = await _context.CCvetransportes.FindAsync(id);
            if (cCvetransporte == null)
            {
                return NotFound();
            }
            return View(cCvetransporte);
        }

        // POST: CCvetransportes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idcve,Clave,Descripcion,Fivigencia,Ffvigencia,Version,Revision,Fpublicacion")] CCvetransporte cCvetransporte)
        {
            if (id != cCvetransporte.Idcve)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cCvetransporte);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CCvetransporteExists(cCvetransporte.Idcve))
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
            return View(cCvetransporte);
        }

        // GET: CCvetransportes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CCvetransportes == null)
            {
                return NotFound();
            }

            var cCvetransporte = await _context.CCvetransportes
                .FirstOrDefaultAsync(m => m.Idcve == id);
            if (cCvetransporte == null)
            {
                return NotFound();
            }

            return View(cCvetransporte);
        }

        // POST: CCvetransportes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CCvetransportes == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CCvetransportes'  is null.");
            }
            var cCvetransporte = await _context.CCvetransportes.FindAsync(id);
            if (cCvetransporte != null)
            {
                _context.CCvetransportes.Remove(cCvetransporte);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CCvetransporteExists(int id)
        {
          return (_context.CCvetransportes?.Any(e => e.Idcve == id)).GetValueOrDefault();
        }
    }
}
