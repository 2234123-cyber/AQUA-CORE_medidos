using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.ContractsCatalog
{
    public class CTipocontratoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipocontratoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTipocontrato> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipocontratos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipocontratos.OrderBy(e => e.IdtipoContrato).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipocontratoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipocontratos == null)
            {
                return NotFound();
            }

            var cTipocontrato = await _context.CTipocontratos
                .FirstOrDefaultAsync(m => m.IdtipoContrato == id);
            if (cTipocontrato == null)
            {
                return NotFound();
            }

            return View(cTipocontrato);
        }

        // GET: CTipocontratoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipocontratoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoContrato,ClaveTipoContrato,Descripcion")] CTipocontrato cTipocontrato)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipocontrato);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipocontrato);
        }

        // GET: CTipocontratoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipocontratos == null)
            {
                return NotFound();
            }

            var cTipocontrato = await _context.CTipocontratos.FindAsync(id);
            if (cTipocontrato == null)
            {
                return NotFound();
            }
            return View(cTipocontrato);
        }

        // POST: CTipocontratoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoContrato,ClaveTipoContrato,Descripcion")] CTipocontrato cTipocontrato)
        {
            if (id != cTipocontrato.IdtipoContrato)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipocontrato);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipocontratoExists(cTipocontrato.IdtipoContrato))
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
            return View(cTipocontrato);
        }

        // GET: CTipocontratoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipocontratos == null)
            {
                return NotFound();
            }

            var cTipocontrato = await _context.CTipocontratos
                .FirstOrDefaultAsync(m => m.IdtipoContrato == id);
            if (cTipocontrato == null)
            {
                return NotFound();
            }

            return View(cTipocontrato);
        }

        // POST: CTipocontratoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipocontratos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipocontratos'  is null.");
            }
            var cTipocontrato = await _context.CTipocontratos.FindAsync(id);
            if (cTipocontrato != null)
            {
                _context.CTipocontratos.Remove(cTipocontrato);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipocontratoExists(int id)
        {
            return (_context.CTipocontratos?.Any(e => e.IdtipoContrato == id)).GetValueOrDefault();
        }
    }
}
