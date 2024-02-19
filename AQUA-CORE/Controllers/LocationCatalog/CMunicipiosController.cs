using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.LocationCatalog
{
    public class CMunicipiosController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CMunicipiosController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: TaxRegimeController
        List<CMunicipio> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CMunicipios.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CMunicipios.OrderBy(e => e.Idmunicipio).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }
        // GET: TaxRegimeController/Details/5




        // GET: CMunicipios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CMunicipios == null)
            {
                return NotFound();
            }

            var cMunicipio = await _context.CMunicipios
                .FirstOrDefaultAsync(m => m.Idmunicipio == id);
            if (cMunicipio == null)
            {
                return NotFound();
            }

            return View(cMunicipio);
        }

        // GET: CMunicipios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CMunicipios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idmunicipio,CMunicipio1,CEstado,Descripcion")] CMunicipio cMunicipio)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cMunicipio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cMunicipio);
        }

        // GET: CMunicipios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CMunicipios == null)
            {
                return NotFound();
            }

            var cMunicipio = await _context.CMunicipios.FindAsync(id);
            if (cMunicipio == null)
            {
                return NotFound();
            }
            return View(cMunicipio);
        }

        // POST: CMunicipios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idmunicipio,CMunicipio1,CEstado,Descripcion")] CMunicipio cMunicipio)
        {
            if (id != cMunicipio.Idmunicipio)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cMunicipio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CMunicipioExists(cMunicipio.Idmunicipio))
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
            return View(cMunicipio);
        }

        // GET: CMunicipios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CMunicipios == null)
            {
                return NotFound();
            }

            var cMunicipio = await _context.CMunicipios
                .FirstOrDefaultAsync(m => m.Idmunicipio == id);
            if (cMunicipio == null)
            {
                return NotFound();
            }

            return View(cMunicipio);
        }

        // POST: CMunicipios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CMunicipios == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CMunicipios'  is null.");
            }
            var cMunicipio = await _context.CMunicipios.FindAsync(id);
            if (cMunicipio != null)
            {
                _context.CMunicipios.Remove(cMunicipio);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CMunicipioExists(int id)
        {
            return (_context.CMunicipios?.Any(e => e.Idmunicipio == id)).GetValueOrDefault();
        }
    }
}
