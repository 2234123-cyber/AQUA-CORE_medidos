using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipocarroesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipocarroesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }
        List<CTipocarro> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipocarros.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipocarros.OrderBy(e => e.IdtipoCarro).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipocarroes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipocarros == null)
            {
                return NotFound();
            }

            var cTipocarro = await _context.CTipocarros
                .FirstOrDefaultAsync(m => m.IdtipoCarro == id);
            if (cTipocarro == null)
            {
                return NotFound();
            }

            return View(cTipocarro);
        }

        // GET: CTipocarroes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipocarroes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoCarro,Clave,TipoCarro,Descripcion,Fivigencia,Ffvigencia")] CTipocarro cTipocarro)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipocarro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipocarro);
        }

        // GET: CTipocarroes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipocarros == null)
            {
                return NotFound();
            }

            var cTipocarro = await _context.CTipocarros.FindAsync(id);
            if (cTipocarro == null)
            {
                return NotFound();
            }
            return View(cTipocarro);
        }

        // POST: CTipocarroes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoCarro,Clave,TipoCarro,Descripcion,Fivigencia,Ffvigencia")] CTipocarro cTipocarro)
        {
            if (id != cTipocarro.IdtipoCarro)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipocarro);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipocarroExists(cTipocarro.IdtipoCarro))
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
            return View(cTipocarro);
        }

        // GET: CTipocarroes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipocarros == null)
            {
                return NotFound();
            }

            var cTipocarro = await _context.CTipocarros
                .FirstOrDefaultAsync(m => m.IdtipoCarro == id);
            if (cTipocarro == null)
            {
                return NotFound();
            }

            return View(cTipocarro);
        }

        // POST: CTipocarroes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipocarros == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipocarros'  is null.");
            }
            var cTipocarro = await _context.CTipocarros.FindAsync(id);
            if (cTipocarro != null)
            {
                _context.CTipocarros.Remove(cTipocarro);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipocarroExists(int id)
        {
            return (_context.CTipocarros?.Any(e => e.IdtipoCarro == id)).GetValueOrDefault();
        }
    }
}
