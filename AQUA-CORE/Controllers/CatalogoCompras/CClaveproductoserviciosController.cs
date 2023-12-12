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
    public class CClaveproductoserviciosController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CClaveproductoserviciosController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CClaveproductoservicios
        List<CClaveproductoservicio> listClavServ;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listClavServ = _context.CClaveproductoservicios.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var ClavServ = listClavServ.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CClaveproductoservicios.OrderBy(e => e.IdprodServ).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(ClavServ);
            //Paginación
        }

        // GET: CClaveproductoservicios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CClaveproductoservicios == null)
            {
                return NotFound();
            }

            var cClaveproductoservicio = await _context.CClaveproductoservicios
                .FirstOrDefaultAsync(m => m.IdprodServ == id);
            if (cClaveproductoservicio == null)
            {
                return NotFound();
            }

            return View(cClaveproductoservicio);
        }

        // GET: CClaveproductoservicios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CClaveproductoservicios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdprodServ,ClaveProdServ,Descripcion")] CClaveproductoservicio cClaveproductoservicio)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cClaveproductoservicio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cClaveproductoservicio);
        }

        // GET: CClaveproductoservicios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CClaveproductoservicios == null)
            {
                return NotFound();
            }

            var cClaveproductoservicio = await _context.CClaveproductoservicios.FindAsync(id);
            if (cClaveproductoservicio == null)
            {
                return NotFound();
            }
            return View(cClaveproductoservicio);
        }

        // POST: CClaveproductoservicios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdprodServ,ClaveProdServ,Descripcion")] CClaveproductoservicio cClaveproductoservicio)
        {
            if (id != cClaveproductoservicio.IdprodServ)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cClaveproductoservicio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CClaveproductoservicioExists(cClaveproductoservicio.IdprodServ))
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
            return View(cClaveproductoservicio);
        }

        // GET: CClaveproductoservicios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CClaveproductoservicios == null)
            {
                return NotFound();
            }

            var cClaveproductoservicio = await _context.CClaveproductoservicios
                .FirstOrDefaultAsync(m => m.IdprodServ == id);
            if (cClaveproductoservicio == null)
            {
                return NotFound();
            }

            return View(cClaveproductoservicio);
        }

        // POST: CClaveproductoservicios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CClaveproductoservicios == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CClaveproductoservicios'  is null.");
            }
            var cClaveproductoservicio = await _context.CClaveproductoservicios.FindAsync(id);
            if (cClaveproductoservicio != null)
            {
                _context.CClaveproductoservicios.Remove(cClaveproductoservicio);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CClaveproductoservicioExists(int id)
        {
          return (_context.CClaveproductoservicios?.Any(e => e.IdprodServ == id)).GetValueOrDefault();
        }
    }
}
