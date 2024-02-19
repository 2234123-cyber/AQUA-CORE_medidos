using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipoetiquetumsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipoetiquetumsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: TaxRegimeController
        List<CTipoetiquetum> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipoetiqueta.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipoetiqueta.OrderBy(e => e.IdtipoEtiqueta).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipoetiquetums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipoetiqueta == null)
            {
                return NotFound();
            }

            var cTipoetiquetum = await _context.CTipoetiqueta
                .FirstOrDefaultAsync(m => m.IdtipoEtiqueta == id);
            if (cTipoetiquetum == null)
            {
                return NotFound();
            }

            return View(cTipoetiquetum);
        }

        // GET: CTipoetiquetums/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipoetiquetums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoEtiqueta,Descripcion")] CTipoetiquetum cTipoetiquetum)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipoetiquetum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipoetiquetum);
        }

        // GET: CTipoetiquetums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipoetiqueta == null)
            {
                return NotFound();
            }

            var cTipoetiquetum = await _context.CTipoetiqueta.FindAsync(id);
            if (cTipoetiquetum == null)
            {
                return NotFound();
            }
            return View(cTipoetiquetum);
        }

        // POST: CTipoetiquetums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoEtiqueta,Descripcion")] CTipoetiquetum cTipoetiquetum)
        {
            if (id != cTipoetiquetum.IdtipoEtiqueta)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipoetiquetum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipoetiquetumExists(cTipoetiquetum.IdtipoEtiqueta))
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
            return View(cTipoetiquetum);
        }

        // GET: CTipoetiquetums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipoetiqueta == null)
            {
                return NotFound();
            }

            var cTipoetiquetum = await _context.CTipoetiqueta
                .FirstOrDefaultAsync(m => m.IdtipoEtiqueta == id);
            if (cTipoetiquetum == null)
            {
                return NotFound();
            }

            return View(cTipoetiquetum);
        }

        // POST: CTipoetiquetums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipoetiqueta == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipoetiqueta'  is null.");
            }
            var cTipoetiquetum = await _context.CTipoetiqueta.FindAsync(id);
            if (cTipoetiquetum != null)
            {
                _context.CTipoetiqueta.Remove(cTipoetiquetum);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipoetiquetumExists(int id)
        {
            return (_context.CTipoetiqueta?.Any(e => e.IdtipoEtiqueta == id)).GetValueOrDefault();
        }
    }
}
