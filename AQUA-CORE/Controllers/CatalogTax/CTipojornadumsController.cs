using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipojornadumsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipojornadumsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }
        List<CTipojornadum> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipojornada.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipojornada.OrderBy(e => e.IdtipoJornada).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipojornadums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipojornada == null)
            {
                return NotFound();
            }

            var cTipojornadum = await _context.CTipojornada
                .FirstOrDefaultAsync(m => m.IdtipoJornada == id);
            if (cTipojornadum == null)
            {
                return NotFound();
            }

            return View(cTipojornadum);
        }

        // GET: CTipojornadums/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipojornadums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoJornada,ClaveTipoComprobante,Descripcion")] CTipojornadum cTipojornadum)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipojornadum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipojornadum);
        }

        // GET: CTipojornadums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipojornada == null)
            {
                return NotFound();
            }

            var cTipojornadum = await _context.CTipojornada.FindAsync(id);
            if (cTipojornadum == null)
            {
                return NotFound();
            }
            return View(cTipojornadum);
        }

        // POST: CTipojornadums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoJornada,ClaveTipoComprobante,Descripcion")] CTipojornadum cTipojornadum)
        {
            if (id != cTipojornadum.IdtipoJornada)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipojornadum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipojornadumExists(cTipojornadum.IdtipoJornada))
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
            return View(cTipojornadum);
        }

        // GET: CTipojornadums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipojornada == null)
            {
                return NotFound();
            }

            var cTipojornadum = await _context.CTipojornada
                .FirstOrDefaultAsync(m => m.IdtipoJornada == id);
            if (cTipojornadum == null)
            {
                return NotFound();
            }

            return View(cTipojornadum);
        }

        // POST: CTipojornadums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipojornada == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipojornada'  is null.");
            }
            var cTipojornadum = await _context.CTipojornada.FindAsync(id);
            if (cTipojornadum != null)
            {
                _context.CTipojornada.Remove(cTipojornadum);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipojornadumExists(int id)
        {
            return (_context.CTipojornada?.Any(e => e.IdtipoJornada == id)).GetValueOrDefault();
        }
    }
}
