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
    public class CContenedormaritimoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CContenedormaritimoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CContenedormaritimoes
        List<CContenedormaritimo> listOfContM;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfContM = _context.CContenedormaritimos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var ContM = listOfContM.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CContenedormaritimos.OrderBy(e => e.Idcmaritimo).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(ContM);
            //Paginación
        }

        // GET: CContenedormaritimoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CContenedormaritimos == null)
            {
                return NotFound();
            }

            var cContenedormaritimo = await _context.CContenedormaritimos
                .FirstOrDefaultAsync(m => m.Idcmaritimo == id);
            if (cContenedormaritimo == null)
            {
                return NotFound();
            }

            return View(cContenedormaritimo);
        }

        // GET: CContenedormaritimoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CContenedormaritimoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idcmaritimo,ClaveContenedor,Descripcion,Fivigencia,Ffvigencia")] CContenedormaritimo cContenedormaritimo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cContenedormaritimo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cContenedormaritimo);
        }

        // GET: CContenedormaritimoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CContenedormaritimos == null)
            {
                return NotFound();
            }

            var cContenedormaritimo = await _context.CContenedormaritimos.FindAsync(id);
            if (cContenedormaritimo == null)
            {
                return NotFound();
            }
            return View(cContenedormaritimo);
        }

        // POST: CContenedormaritimoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idcmaritimo,ClaveContenedor,Descripcion,Fivigencia,Ffvigencia")] CContenedormaritimo cContenedormaritimo)
        {
            if (id != cContenedormaritimo.Idcmaritimo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cContenedormaritimo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CContenedormaritimoExists(cContenedormaritimo.Idcmaritimo))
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
            return View(cContenedormaritimo);
        }

        // GET: CContenedormaritimoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CContenedormaritimos == null)
            {
                return NotFound();
            }

            var cContenedormaritimo = await _context.CContenedormaritimos
                .FirstOrDefaultAsync(m => m.Idcmaritimo == id);
            if (cContenedormaritimo == null)
            {
                return NotFound();
            }

            return View(cContenedormaritimo);
        }

        // POST: CContenedormaritimoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CContenedormaritimos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CContenedormaritimos'  is null.");
            }
            var cContenedormaritimo = await _context.CContenedormaritimos.FindAsync(id);
            if (cContenedormaritimo != null)
            {
                _context.CContenedormaritimos.Remove(cContenedormaritimo);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CContenedormaritimoExists(int id)
        {
          return (_context.CContenedormaritimos?.Any(e => e.Idcmaritimo == id)).GetValueOrDefault();
        }
    }
}
