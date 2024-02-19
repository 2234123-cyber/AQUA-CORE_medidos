using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;


namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipodeserviciosController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipodeserviciosController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTipodeservicio> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipodeservicios.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipodeservicios.OrderBy(e => e.Idtservicio).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipodeservicios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipodeservicios == null)
            {
                return NotFound();
            }

            var cTipodeservicio = await _context.CTipodeservicios
                .FirstOrDefaultAsync(m => m.Idtservicio == id);
            if (cTipodeservicio == null)
            {
                return NotFound();
            }

            return View(cTipodeservicio);
        }

        // GET: CTipodeservicios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipodeservicios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idtservicio,Clave,Descripcion,Fivigencia,Ffvigencia")] CTipodeservicio cTipodeservicio)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipodeservicio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipodeservicio);
        }

        // GET: CTipodeservicios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipodeservicios == null)
            {
                return NotFound();
            }

            var cTipodeservicio = await _context.CTipodeservicios.FindAsync(id);
            if (cTipodeservicio == null)
            {
                return NotFound();
            }
            return View(cTipodeservicio);
        }

        // POST: CTipodeservicios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idtservicio,Clave,Descripcion,Fivigencia,Ffvigencia")] CTipodeservicio cTipodeservicio)
        {
            if (id != cTipodeservicio.Idtservicio)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipodeservicio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipodeservicioExists(cTipodeservicio.Idtservicio))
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
            return View(cTipodeservicio);
        }

        // GET: CTipodeservicios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipodeservicios == null)
            {
                return NotFound();
            }

            var cTipodeservicio = await _context.CTipodeservicios
                .FirstOrDefaultAsync(m => m.Idtservicio == id);
            if (cTipodeservicio == null)
            {
                return NotFound();
            }

            return View(cTipodeservicio);
        }

        // POST: CTipodeservicios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipodeservicios == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipodeservicios'  is null.");
            }
            var cTipodeservicio = await _context.CTipodeservicios.FindAsync(id);
            if (cTipodeservicio != null)
            {
                _context.CTipodeservicios.Remove(cTipodeservicio);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipodeservicioExists(int id)
        {
            return (_context.CTipodeservicios?.Any(e => e.Idtservicio == id)).GetValueOrDefault();
        }
    }
}
