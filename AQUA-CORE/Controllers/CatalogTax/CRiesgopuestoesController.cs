using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CRiesgopuestoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CRiesgopuestoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: TaxRegimeController
        List<CRiesgopuesto> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CRiesgopuestos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CRiesgopuestos.OrderBy(e => e.Id).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CRiesgopuestoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CRiesgopuestos == null)
            {
                return NotFound();
            }

            var cRiesgopuesto = await _context.CRiesgopuestos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cRiesgopuesto == null)
            {
                return NotFound();
            }

            return View(cRiesgopuesto);
        }

        // GET: CRiesgopuestoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CRiesgopuestoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CRiesgoPuesto1,Descripcion,Id")] CRiesgopuesto cRiesgopuesto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cRiesgopuesto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cRiesgopuesto);
        }

        // GET: CRiesgopuestoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CRiesgopuestos == null)
            {
                return NotFound();
            }

            var cRiesgopuesto = await _context.CRiesgopuestos.FindAsync(id);
            if (cRiesgopuesto == null)
            {
                return NotFound();
            }
            return View(cRiesgopuesto);
        }

        // POST: CRiesgopuestoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CRiesgoPuesto1,Descripcion,Id")] CRiesgopuesto cRiesgopuesto)
        {
            if (id != cRiesgopuesto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cRiesgopuesto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CRiesgopuestoExists(cRiesgopuesto.Id))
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
            return View(cRiesgopuesto);
        }

        // GET: CRiesgopuestoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CRiesgopuestos == null)
            {
                return NotFound();
            }

            var cRiesgopuesto = await _context.CRiesgopuestos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cRiesgopuesto == null)
            {
                return NotFound();
            }

            return View(cRiesgopuesto);
        }

        // POST: CRiesgopuestoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CRiesgopuestos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CRiesgopuestos'  is null.");
            }
            var cRiesgopuesto = await _context.CRiesgopuestos.FindAsync(id);
            if (cRiesgopuesto != null)
            {
                _context.CRiesgopuestos.Remove(cRiesgopuesto);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CRiesgopuestoExists(int id)
        {
            return (_context.CRiesgopuestos?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
