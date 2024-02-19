using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipoestacionsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipoestacionsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }
        List<CTipoestacion> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipoestacions.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipoestacions.OrderBy(e => e.Idtestacion).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipoestacions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipoestacions == null)
            {
                return NotFound();
            }

            var cTipoestacion = await _context.CTipoestacions
                .FirstOrDefaultAsync(m => m.Idtestacion == id);
            if (cTipoestacion == null)
            {
                return NotFound();
            }

            return View(cTipoestacion);
        }

        // GET: CTipoestacions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipoestacions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idtestacion,ClaveEstacion,DescripcionEstacion,ClaveTransporte,Fivigencia,Ffvigencia")] CTipoestacion cTipoestacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipoestacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipoestacion);
        }

        // GET: CTipoestacions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipoestacions == null)
            {
                return NotFound();
            }

            var cTipoestacion = await _context.CTipoestacions.FindAsync(id);
            if (cTipoestacion == null)
            {
                return NotFound();
            }
            return View(cTipoestacion);
        }

        // POST: CTipoestacions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idtestacion,ClaveEstacion,DescripcionEstacion,ClaveTransporte,Fivigencia,Ffvigencia")] CTipoestacion cTipoestacion)
        {
            if (id != cTipoestacion.Idtestacion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipoestacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipoestacionExists(cTipoestacion.Idtestacion))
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
            return View(cTipoestacion);
        }

        // GET: CTipoestacions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipoestacions == null)
            {
                return NotFound();
            }

            var cTipoestacion = await _context.CTipoestacions
                .FirstOrDefaultAsync(m => m.Idtestacion == id);
            if (cTipoestacion == null)
            {
                return NotFound();
            }

            return View(cTipoestacion);
        }

        // POST: CTipoestacions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipoestacions == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipoestacions'  is null.");
            }
            var cTipoestacion = await _context.CTipoestacions.FindAsync(id);
            if (cTipoestacion != null)
            {
                _context.CTipoestacions.Remove(cTipoestacion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipoestacionExists(int id)
        {
            return (_context.CTipoestacions?.Any(e => e.Idtestacion == id)).GetValueOrDefault();
        }
    }
}
