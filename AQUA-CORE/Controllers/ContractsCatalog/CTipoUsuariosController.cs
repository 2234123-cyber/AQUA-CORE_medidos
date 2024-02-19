using AQUA_CORE.Models;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.ContractsCatalog
{
    public class CTipoUsuariosController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CTipoUsuariosController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        List<CTipoUsuario> listaDeProductos;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeProductos = _context.CTipoUsuarios.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var usuarios = listaDeProductos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CTipoUsuarios.OrderBy(e => e.Id).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(usuarios);
            //Paginación
        }

        // GET: CTipoUsuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CTipoUsuarios == null)
            {
                return NotFound();
            }

            var cTipoUsuario = await _context.CTipoUsuarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cTipoUsuario == null)
            {
                return NotFound();
            }

            return View(cTipoUsuario);
        }

        // GET: CTipoUsuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CTipoUsuarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Descripcion")] CTipoUsuario cTipoUsuario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cTipoUsuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cTipoUsuario);
        }

        // GET: CTipoUsuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CTipoUsuarios == null)
            {
                return NotFound();
            }

            var cTipoUsuario = await _context.CTipoUsuarios.FindAsync(id);
            if (cTipoUsuario == null)
            {
                return NotFound();
            }
            return View(cTipoUsuario);
        }

        // POST: CTipoUsuarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Descripcion")] CTipoUsuario cTipoUsuario)
        {
            if (id != cTipoUsuario.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cTipoUsuario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CTipoUsuarioExists(cTipoUsuario.Id))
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
            return View(cTipoUsuario);
        }

        // GET: CTipoUsuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CTipoUsuarios == null)
            {
                return NotFound();
            }

            var cTipoUsuario = await _context.CTipoUsuarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cTipoUsuario == null)
            {
                return NotFound();
            }

            return View(cTipoUsuario);
        }

        // POST: CTipoUsuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CTipoUsuarios == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CTipoUsuarios'  is null.");
            }
            var cTipoUsuario = await _context.CTipoUsuarios.FindAsync(id);
            if (cTipoUsuario != null)
            {
                _context.CTipoUsuarios.Remove(cTipoUsuario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CTipoUsuarioExists(int id)
        {
            return (_context.CTipoUsuarios?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
