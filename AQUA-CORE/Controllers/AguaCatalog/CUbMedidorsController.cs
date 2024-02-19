using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.AguaCatalaog
{
    public class CUbMedidorsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CUbMedidor> listOfUb = new();

        public CUbMedidorsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CUbMedidors
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfUb = _context.CUbMedidors.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var Ub = listOfUb.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CUbMedidors.OrderBy(e => e.IdUbmedidor).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(Ub);
            //Paginación
        }

        // GET: CUbMedidors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CUbMedidors == null)
            {
                return NotFound();
            }

            var cUbMedidor = await _context.CUbMedidors
                .FirstOrDefaultAsync(m => m.IdUbmedidor == id);
            if (cUbMedidor == null)
            {
                return NotFound();
            }

            return View(cUbMedidor);
        }

        // GET: CUbMedidors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CUbMedidors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdUbmedidor,Descripcion")] CUbMedidor cUbMedidor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cUbMedidor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cUbMedidor);
        }

        // GET: CUbMedidors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CUbMedidors == null)
            {
                return NotFound();
            }

            var cUbMedidor = await _context.CUbMedidors.FindAsync(id);
            if (cUbMedidor == null)
            {
                return NotFound();
            }
            return View(cUbMedidor);
        }

        // POST: CUbMedidors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdUbmedidor,Descripcion")] CUbMedidor cUbMedidor)
        {
            if (id != cUbMedidor.IdUbmedidor)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cUbMedidor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CUbMedidorExists(cUbMedidor.IdUbmedidor))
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
            return View(cUbMedidor);
        }

        // GET: CUbMedidors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CUbMedidors == null)
            {
                return NotFound();
            }

            var cUbMedidor = await _context.CUbMedidors
                .FirstOrDefaultAsync(m => m.IdUbmedidor == id);
            if (cUbMedidor == null)
            {
                return NotFound();
            }

            return View(cUbMedidor);
        }

        // POST: CUbMedidors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CUbMedidors == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CUbMedidors'  is null.");
            }
            var cUbMedidor = await _context.CUbMedidors.FindAsync(id);
            if (cUbMedidor != null)
            {
                _context.CUbMedidors.Remove(cUbMedidor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CUbMedidorExists(int id)
        {
            return (_context.CUbMedidors?.Any(e => e.IdUbmedidor == id)).GetValueOrDefault();
        }
    }
}
