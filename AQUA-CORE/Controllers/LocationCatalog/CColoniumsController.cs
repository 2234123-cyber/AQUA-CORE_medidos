using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.Colonias
{
    public class CColoniumsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CColoniumsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CColoniums
        List<CColonium> listCol;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listCol = _context.CColonia.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var col = listCol.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CColonia.OrderBy(e => e.Idcolonia).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(col);
            //Paginación
        }

        // GET: CColoniums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CColonia == null)
            {
                return NotFound();
            }

            var cColonium = await _context.CColonia
                .FirstOrDefaultAsync(m => m.Idcolonia == id);
            if (cColonium == null)
            {
                return NotFound();
            }

            return View(cColonium);
        }

        // GET: CColoniums/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CColoniums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idcolonia,CColonia,CCodigoPostal,NomAsentamiento")] CColonium cColonium)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cColonium);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cColonium);
        }

        // GET: CColoniums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CColonia == null)
            {
                return NotFound();
            }

            var cColonium = await _context.CColonia.FindAsync(id);
            if (cColonium == null)
            {
                return NotFound();
            }
            return View(cColonium);
        }

        // POST: CColoniums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idcolonia,CColonia,CCodigoPostal,NomAsentamiento")] CColonium cColonium)
        {
            if (id != cColonium.Idcolonia)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cColonium);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CColoniumExists(cColonium.Idcolonia))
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
            return View(cColonium);
        }

        // GET: CColoniums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CColonia == null)
            {
                return NotFound();
            }

            var cColonium = await _context.CColonia
                .FirstOrDefaultAsync(m => m.Idcolonia == id);
            if (cColonium == null)
            {
                return NotFound();
            }

            return View(cColonium);
        }

        // POST: CColoniums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CColonia == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CColonia'  is null.");
            }
            var cColonium = await _context.CColonia.FindAsync(id);
            if (cColonium != null)
            {
                _context.CColonia.Remove(cColonium);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CColoniumExists(int id)
        {
            return (_context.CColonia?.Any(e => e.Idcolonia == id)).GetValueOrDefault();
        }
    }
}
