using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CGrupoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CGrupo> listaDeCGrupo = new(); // Inicializamos la lista

        public CGrupoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CGrupoes
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeCGrupo = _context.CGrupos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var grupos = listaDeCGrupo.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CGrupos.OrderBy(e => e.Idgrupo).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(grupos);
            //Paginación
        }

        // GET: CGrupoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CGrupos == null)
            {
                return NotFound();
            }

            var cGrupo = await _context.CGrupos
                .FirstOrDefaultAsync(m => m.Idgrupo == id);
            if (cGrupo == null)
            {
                return NotFound();
            }

            return View(cGrupo);
        }

        // GET: CGrupoes/Create
        public IActionResult Create()
        {
            var viewModelGrupo = new CGrupo(); // Crea una instancia del modelo de vista
            return View(viewModelGrupo); // Pasa el modelo de vista a la vista
        }

        // POST: CGrupoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CGrupo cGrupo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.CGrupos.Add(cGrupo);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cGrupo);
        }

        // GET: CGrupoes/Edit/5
        public ActionResult Edit(int? id)
        {
            var viewModel = _context.CGrupos.Find(id); // Crea una instancia del modelo de vista
            return View(viewModel);
        }

        // POST: CGrupoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CGrupo cGrupo)
        {
            if (id != cGrupo.Idgrupo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cGrupo);
                    _context.SaveChanges();

                    return RedirectToAction("Details", new { id = cGrupo.Idgrupo });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cGrupo);
        }

        // GET: CGrupoes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null || _context.CGrupos == null)
            {
                return NotFound();
            }

            var cGrupo = _context.CGrupos.FirstOrDefault(m => m.Idgrupo == id);
            if (cGrupo == null)
            {
                return NotFound();
            }

            return View(cGrupo);
        }

        // POST: CGrupoes/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var cGrupo = _context.CGrupos.Find(id);
                if (cGrupo == null)
                {
                    return NotFound();
                }

                _context.CGrupos.Remove(cGrupo);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
