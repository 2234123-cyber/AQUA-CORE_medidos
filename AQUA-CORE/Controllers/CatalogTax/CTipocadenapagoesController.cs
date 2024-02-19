using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipocadenapagoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipocadenapagoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTipocadenapago> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipocadenapagos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipocadenapagos.OrderBy(e => e.IdtipoCadenaPago).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipocadenapagoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipocadenapagos == null)
            {
                return NotFound();
            }

            var cTipocadenapago = await _context.CTipocadenapagos
                .FirstOrDefaultAsync(m => m.IdtipoCadenaPago == id);
            if (cTipocadenapago == null)
            {
                return NotFound();
            }

            return View(cTipocadenapago);
        }

        // GET: CTipocadenapagoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipocadenapagoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoCadenaPago,Clave,Descripcion")] CTipocadenapago cTipocadenapago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipocadenapago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipocadenapago);
        }

        // GET: CTipocadenapagoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipocadenapagos == null)
            {
                return NotFound();
            }

            var cTipocadenapago = await _context.CTipocadenapagos.FindAsync(id);
            if (cTipocadenapago == null)
            {
                return NotFound();
            }
            return View(cTipocadenapago);
        }

        // POST: CTipocadenapagoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoCadenaPago,Clave,Descripcion")] CTipocadenapago cTipocadenapago)
        {
            if (id != cTipocadenapago.IdtipoCadenaPago)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipocadenapago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipocadenapagoExists(cTipocadenapago.IdtipoCadenaPago))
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
            return View(cTipocadenapago);
        }

        // GET: CTipocadenapagoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipocadenapagos == null)
            {
                return NotFound();
            }

            var cTipocadenapago = await _context.CTipocadenapagos
                .FirstOrDefaultAsync(m => m.IdtipoCadenaPago == id);
            if (cTipocadenapago == null)
            {
                return NotFound();
            }

            return View(cTipocadenapago);
        }

        // POST: CTipocadenapagoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipocadenapagos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipocadenapagos'  is null.");
            }
            var cTipocadenapago = await _context.CTipocadenapagos.FindAsync(id);
            if (cTipocadenapago != null)
            {
                _context.CTipocadenapagos.Remove(cTipocadenapago);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipocadenapagoExists(int id)
        {
            return (_context.CTipocadenapagos?.Any(e => e.IdtipoCadenaPago == id)).GetValueOrDefault();
        }
    }
}
