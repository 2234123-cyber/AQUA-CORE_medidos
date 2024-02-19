using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class COrigenrecursoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public COrigenrecursoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<COrigenrecurso> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.COrigenrecursos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.COrigenrecursos.OrderBy(e => e.COrigenRecurso1).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: COrigenrecursoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.COrigenrecursos == null)
            {
                return NotFound();
            }

            var cOrigenrecurso = await _context.COrigenrecursos
                .FirstOrDefaultAsync(m => m.Int == id);
            if (cOrigenrecurso == null)
            {
                return NotFound();
            }

            return View(cOrigenrecurso);
        }

        // GET: COrigenrecursoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: COrigenrecursoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("COrigenRecurso1,Descripcion,Int")] COrigenrecurso cOrigenrecurso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cOrigenrecurso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cOrigenrecurso);
        }

        // GET: COrigenrecursoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.COrigenrecursos == null)
            {
                return NotFound();
            }

            var cOrigenrecurso = await _context.COrigenrecursos.FindAsync(id);
            if (cOrigenrecurso == null)
            {
                return NotFound();
            }
            return View(cOrigenrecurso);
        }

        // POST: COrigenrecursoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("COrigenRecurso1,Descripcion,Int")] COrigenrecurso cOrigenrecurso)
        {
            if (id != cOrigenrecurso.Int)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cOrigenrecurso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!COrigenrecursoExists(cOrigenrecurso.Int))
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
            return View(cOrigenrecurso);
        }

        // GET: COrigenrecursoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.COrigenrecursos == null)
            {
                return NotFound();
            }

            var cOrigenrecurso = await _context.COrigenrecursos
                .FirstOrDefaultAsync(m => m.Int == id);
            if (cOrigenrecurso == null)
            {
                return NotFound();
            }

            return View(cOrigenrecurso);
        }

        // POST: COrigenrecursoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.COrigenrecursos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.COrigenrecursos'  is null.");
            }
            var cOrigenrecurso = await _context.COrigenrecursos.FindAsync(id);
            if (cOrigenrecurso != null)
            {
                _context.COrigenrecursos.Remove(cOrigenrecurso);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool COrigenrecursoExists(int id)
        {
            return (_context.COrigenrecursos?.Any(e => e.Int == id)).GetValueOrDefault();
        }
    }
}
