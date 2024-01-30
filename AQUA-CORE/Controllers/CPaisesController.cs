using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers
{
    public class CPaisesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CPaisesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CPaises
        List<CPaise> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CPaises.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CPaises.OrderBy(e => e.Idpais).Count(); // Total number of elements

            


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CPaises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CPaises == null)
            {
                return NotFound();
            }

            var cPaise = await _context.CPaises
                .FirstOrDefaultAsync(m => m.Idpais == id);
            if (cPaise == null)
            {
                return NotFound();
            }

            return View(cPaise);
        }

        // GET: CPaises/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CPaises/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idpais,Codigo,Pais")] CPaise cPaise)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cPaise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cPaise);
        }

        // GET: CPaises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CPaises == null)
            {
                return NotFound();
            }

            var cPaise = await _context.CPaises.FindAsync(id);
            if (cPaise == null)
            {
                return NotFound();
            }
            return View(cPaise);
        }

        // POST: CPaises/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idpais,Codigo,Pais")] CPaise cPaise)
        {
            if (id != cPaise.Idpais)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cPaise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CPaiseExists(cPaise.Idpais))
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
            return View(cPaise);
        }

        //PruebaCarlos

        // GET: CPaises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CPaises == null)
            {
                return NotFound();
            }

            var cPaise = await _context.CPaises
                .FirstOrDefaultAsync(m => m.Idpais == id);
            if (cPaise == null)
            {
                return NotFound();
            }

            return View(cPaise);
        }

        // POST: CPaises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CPaises == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CPaises'  is null.");
            }
            var cPaise = await _context.CPaises.FindAsync(id);
            if (cPaise != null)
            {
                _context.CPaises.Remove(cPaise);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CPaiseExists(int id)
        {
          return (_context.CPaises?.Any(e => e.Idpais == id)).GetValueOrDefault();
        }
    }
}
