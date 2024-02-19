using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;


namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipoivasController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipoivasController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTipoiva> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipoivas.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipoivas.OrderBy(e => e.IdtipoIva).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipoivas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipoivas == null)
            {
                return NotFound();
            }

            var cTipoiva = await _context.CTipoivas
                .FirstOrDefaultAsync(m => m.IdtipoIva == id);
            if (cTipoiva == null)
            {
                return NotFound();
            }

            return View(cTipoiva);
        }

        // GET: CTipoivas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipoivas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoIva,Tasa,Descripcion")] CTipoiva cTipoiva)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipoiva);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipoiva);
        }

        // GET: CTipoivas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipoivas == null)
            {
                return NotFound();
            }

            var cTipoiva = await _context.CTipoivas.FindAsync(id);
            if (cTipoiva == null)
            {
                return NotFound();
            }
            return View(cTipoiva);
        }

        // POST: CTipoivas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoIva,Tasa,Descripcion")] CTipoiva cTipoiva)
        {
            if (id != cTipoiva.IdtipoIva)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipoiva);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipoivaExists(cTipoiva.IdtipoIva))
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
            return View(cTipoiva);
        }

        // GET: CTipoivas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipoivas == null)
            {
                return NotFound();
            }

            var cTipoiva = await _context.CTipoivas
                .FirstOrDefaultAsync(m => m.IdtipoIva == id);
            if (cTipoiva == null)
            {
                return NotFound();
            }

            return View(cTipoiva);
        }

        // POST: CTipoivas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipoivas == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipoivas'  is null.");
            }
            var cTipoiva = await _context.CTipoivas.FindAsync(id);
            if (cTipoiva != null)
            {
                _context.CTipoivas.Remove(cTipoiva);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipoivaExists(int id)
        {
            return (_context.CTipoivas?.Any(e => e.IdtipoIva == id)).GetValueOrDefault();
        }
    }
}
