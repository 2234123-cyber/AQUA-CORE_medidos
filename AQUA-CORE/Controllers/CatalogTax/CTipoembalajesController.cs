using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;


namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipoembalajesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipoembalajesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTipoembalaje> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipoembalajes.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipoembalajes.OrderBy(e => e.Idtembalaje).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipoembalajes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipoembalajes == null)
            {
                return NotFound();
            }

            var cTipoembalaje = await _context.CTipoembalajes
                .FirstOrDefaultAsync(m => m.Idtembalaje == id);
            if (cTipoembalaje == null)
            {
                return NotFound();
            }

            return View(cTipoembalaje);
        }

        // GET: CTipoembalajes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipoembalajes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idtembalaje,ClaveDeAsignacion,Descripcion,Fivigencia,Ffvigencia")] CTipoembalaje cTipoembalaje)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipoembalaje);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipoembalaje);
        }

        // GET: CTipoembalajes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipoembalajes == null)
            {
                return NotFound();
            }

            var cTipoembalaje = await _context.CTipoembalajes.FindAsync(id);
            if (cTipoembalaje == null)
            {
                return NotFound();
            }
            return View(cTipoembalaje);
        }

        // POST: CTipoembalajes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idtembalaje,ClaveDeAsignacion,Descripcion,Fivigencia,Ffvigencia")] CTipoembalaje cTipoembalaje)
        {
            if (id != cTipoembalaje.Idtembalaje)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipoembalaje);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipoembalajeExists(cTipoembalaje.Idtembalaje))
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
            return View(cTipoembalaje);
        }

        // GET: CTipoembalajes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipoembalajes == null)
            {
                return NotFound();
            }

            var cTipoembalaje = await _context.CTipoembalajes
                .FirstOrDefaultAsync(m => m.Idtembalaje == id);
            if (cTipoembalaje == null)
            {
                return NotFound();
            }

            return View(cTipoembalaje);
        }

        // POST: CTipoembalajes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipoembalajes == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipoembalajes'  is null.");
            }
            var cTipoembalaje = await _context.CTipoembalajes.FindAsync(id);
            if (cTipoembalaje != null)
            {
                _context.CTipoembalajes.Remove(cTipoembalaje);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipoembalajeExists(int id)
        {
            return (_context.CTipoembalajes?.Any(e => e.Idtembalaje == id)).GetValueOrDefault();
        }
    }
}
