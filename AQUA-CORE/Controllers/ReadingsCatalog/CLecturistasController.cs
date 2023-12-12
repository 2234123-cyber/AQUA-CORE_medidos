using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.CatalogReadings
{
    public class CLecturistasController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CLecturistasController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CLecturistas
        List<CLecturista> listRead;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listRead = _context.CLecturistas.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var read = listRead.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CLecturistas.OrderBy(e => e.Id).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(read);
            //Paginación
        }

        // GET: CLecturistas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CLecturistas == null)
            {
                return NotFound();
            }

            var cLecturista = await _context.CLecturistas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cLecturista == null)
            {
                return NotFound();
            }

            return View(cLecturista);
        }

        // GET: CLecturistas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CLecturistas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Telefono")] CLecturista cLecturista)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cLecturista);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cLecturista);
        }

        // GET: CLecturistas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CLecturistas == null)
            {
                return NotFound();
            }

            var cLecturista = await _context.CLecturistas.FindAsync(id);
            if (cLecturista == null)
            {
                return NotFound();
            }
            return View(cLecturista);
        }

        // POST: CLecturistas/Edit/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Telefono")] CLecturista cLecturista)
        {
            if (id != cLecturista.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cLecturista);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CLecturistaExists(cLecturista.Id))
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
            return View(cLecturista);
        }

        // GET: CLecturistas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CLecturistas == null)
            {
                return NotFound();
            }

            var cLecturista = await _context.CLecturistas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cLecturista == null)
            {
                return NotFound();
            }

            return View(cLecturista);
        }

        // POST: CLecturistas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CLecturistas == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CLecturistas'  is null.");
            }
            var cLecturista = await _context.CLecturistas.FindAsync(id);
            if (cLecturista != null)
            {
                _context.CLecturistas.Remove(cLecturista);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CLecturistaExists(int id)
        {
          return (_context.CLecturistas?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
