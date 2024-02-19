using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTiponominasController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTiponominasController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTiponomina> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTiponominas.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTiponominas.OrderBy(e => e.Id).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTiponominas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTiponominas == null)
            {
                return NotFound();
            }

            var cTiponomina = await _context.CTiponominas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cTiponomina == null)
            {
                return NotFound();
            }

            return View(cTiponomina);
        }

        // GET: CTiponominas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTiponominas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CTipoNomina1,Descripcion,Id")] CTiponomina cTiponomina)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTiponomina);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTiponomina);
        }

        // GET: CTiponominas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTiponominas == null)
            {
                return NotFound();
            }

            var cTiponomina = await _context.CTiponominas.FindAsync(id);
            if (cTiponomina == null)
            {
                return NotFound();
            }
            return View(cTiponomina);
        }

        // POST: CTiponominas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CTipoNomina1,Descripcion,Id")] CTiponomina cTiponomina)
        {
            if (id != cTiponomina.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTiponomina);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTiponominaExists(cTiponomina.Id))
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
            return View(cTiponomina);
        }

        // GET: CTiponominas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTiponominas == null)
            {
                return NotFound();
            }

            var cTiponomina = await _context.CTiponominas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cTiponomina == null)
            {
                return NotFound();
            }

            return View(cTiponomina);
        }

        // POST: CTiponominas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTiponominas == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTiponominas'  is null.");
            }
            var cTiponomina = await _context.CTiponominas.FindAsync(id);
            if (cTiponomina != null)
            {
                _context.CTiponominas.Remove(cTiponomina);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTiponominaExists(int id)
        {
            return (_context.CTiponominas?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
