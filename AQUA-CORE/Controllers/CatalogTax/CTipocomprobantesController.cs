using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CTipocomprobantesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipocomprobantesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTipocomprobante> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipocomprobantes.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipocomprobantes.OrderBy(e => e.IdtipoComprobante).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipocomprobantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipocomprobantes == null)
            {
                return NotFound();
            }

            var cTipocomprobante = await _context.CTipocomprobantes
                .FirstOrDefaultAsync(m => m.IdtipoComprobante == id);
            if (cTipocomprobante == null)
            {
                return NotFound();
            }

            return View(cTipocomprobante);
        }

        // GET: CTipocomprobantes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipocomprobantes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdtipoComprobante,ClaveTipoComprobante,Descripcion,ValorMaximo")] CTipocomprobante cTipocomprobante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipocomprobante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipocomprobante);
        }

        // GET: CTipocomprobantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipocomprobantes == null)
            {
                return NotFound();
            }

            var cTipocomprobante = await _context.CTipocomprobantes.FindAsync(id);
            if (cTipocomprobante == null)
            {
                return NotFound();
            }
            return View(cTipocomprobante);
        }

        // POST: CTipocomprobantes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdtipoComprobante,ClaveTipoComprobante,Descripcion,ValorMaximo")] CTipocomprobante cTipocomprobante)
        {
            if (id != cTipocomprobante.IdtipoComprobante)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipocomprobante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipocomprobanteExists(cTipocomprobante.IdtipoComprobante))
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
            return View(cTipocomprobante);
        }

        // GET: CTipocomprobantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipocomprobantes == null)
            {
                return NotFound();
            }

            var cTipocomprobante = await _context.CTipocomprobantes
                .FirstOrDefaultAsync(m => m.IdtipoComprobante == id);
            if (cTipocomprobante == null)
            {
                return NotFound();
            }

            return View(cTipocomprobante);
        }

        // POST: CTipocomprobantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipocomprobantes == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipocomprobantes'  is null.");
            }
            var cTipocomprobante = await _context.CTipocomprobantes.FindAsync(id);
            if (cTipocomprobante != null)
            {
                _context.CTipocomprobantes.Remove(cTipocomprobante);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //Validación

        private bool CTipocomprobanteExists(int id)
        {
            return (_context.CTipocomprobantes?.Any(e => e.IdtipoComprobante == id)).GetValueOrDefault();
        }
    }
}
