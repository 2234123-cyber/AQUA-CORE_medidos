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
    public class CImpuestoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CImpuesto> listaDeImpuestos = new(); // Inicializamos la lista

        public CImpuestoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CImpuestoes
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeImpuestos = _context.CImpuestos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var diametros = listaDeImpuestos.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CImpuestos.OrderBy(e => e.Idimpuesto).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(diametros);
            //Paginación
        }

        // GET: CImpuestoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CImpuestos == null)
            {
                return NotFound();
            }

            var cImpuesto = await _context.CImpuestos.FirstOrDefaultAsync(m => m.Idimpuesto == id);
            if (cImpuesto == null)
            {
                return NotFound();
            }

            return View(cImpuesto);
        }

        // GET: CImpuestoes/Create
        public IActionResult Create()
        {
            var viewModelImpuestos = new CImpuesto(); // Crea una instancia del modelo de vista
            return View(viewModelImpuestos); // Pasa el modelo de vista a la vista
        }

        // POST: CImpuestoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CImpuesto cImpuesto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.CImpuestos.Add(cImpuesto);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cImpuesto);
        }

        // GET: CImpuestoes/Edit/5
        public ActionResult Edit(int? id)
        {
            var cImpuesto = _context.CImpuestos.Find(id);
            return View(cImpuesto);
        }

        // POST: CImpuestoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CImpuesto cImpuesto)
        {
            if (id != cImpuesto.Idimpuesto)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cImpuesto);
                    _context.SaveChanges();

                    return RedirectToAction("Details", new { id = cImpuesto.Idimpuesto });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cImpuesto);
        }

        // GET: CImpuestoes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null || _context.CImpuestos == null)
            {
                return NotFound();
            }

            var cImpuesto = _context.CImpuestos.FirstOrDefault(m => m.Idimpuesto == id);
            if (cImpuesto == null)
            {
                return NotFound();
            }

            return View(cImpuesto);
        }

        // POST: CImpuestoes/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var cImpuesto = _context.CImpuestos.Find(id);
                if (cImpuesto == null)
                {
                    return NotFound();
                }

                _context.CImpuestos.Remove(cImpuesto);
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
