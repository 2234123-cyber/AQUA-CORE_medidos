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
    public class CEstacionesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CEstacione> listaDeEstaciones = new(); // Inicializamos la lista

        public CEstacionesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CEstaciones
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeEstaciones = _context.CEstaciones.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var Estaciones = listaDeEstaciones.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CEstaciones.OrderBy(e => e.Idestacion).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(Estaciones);
            //Paginación
        }

        // GET: CEstaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CEstaciones == null)
            {
                return NotFound();
            }

            var cEstacione = await _context.CEstaciones
                .FirstOrDefaultAsync(m => m.Idestacion == id);
            if (cEstacione == null)
            {
                return NotFound();
            }

            return View(cEstacione);
        }

        // GET: CEstaciones/Create
        public IActionResult Create()
        {
            var viewModelEstaciones = new CEstacione(); // Crea una instancia del modelo de vista
            return View(viewModelEstaciones); // Pasa el modelo de vista a la vista
        }

        // POST: CEstaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CEstacione cEstacione)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.CEstaciones.Add(cEstacione);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cEstacione);
        }

        // GET: CEstaciones/Edit/5
        public ActionResult Edit(int? id)
        {
            var viewModel = _context.CEstaciones.Find(id); // Crea una instancia del modelo de vista
            return View(viewModel);
        }

        // POST: CEstaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CEstacione cEstacione)
        {
            if (id != cEstacione.Idestacion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cEstacione);
                    _context.SaveChanges();

                    return RedirectToAction("Details", new { id = cEstacione.Idestacion });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cEstacione);
        }

        // GET: CEstaciones/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null || _context.CEstaciones == null)
            {
                return NotFound();
            }

            var cEstacione = _context.CEstaciones.FirstOrDefault(m => m.Idestacion == id);
            if (cEstacione == null)
            {
                return NotFound();
            }

            return View(cEstacione);
        }

        // POST: CEstaciones/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var cEstacione = _context.CEstaciones.Find(id);
                if (cEstacione == null)
                {
                    return NotFound();
                }

                _context.CEstaciones.Remove(cEstacione);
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
