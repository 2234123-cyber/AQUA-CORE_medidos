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
    public class CMonedumsController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CMonedum> listaDeMonedum = new(); // Inicializamos la lista

        public CMonedumsController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CMonedums
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeMonedum = _context.CMoneda.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var monedums = listaDeMonedum.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CMoneda.OrderBy(e => e.Idmoneda).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(monedums);
            //Paginación
        }

        // GET: CMonedums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CMoneda == null)
            {
                return NotFound();
            }

            var cMonedum = await _context.CMoneda
                .FirstOrDefaultAsync(m => m.Idmoneda == id);
            if (cMonedum == null)
            {
                return NotFound();
            }

            return View(cMonedum);
        }

        // GET: CMonedums/Create
        public ActionResult Create()
        {
            var viewModelMonedum = new CMonedum(); // Crea una instancia del modelo de vista
            return View(viewModelMonedum); // Pasa el modelo de vista a la vista
        }

        // POST: CMonedums/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CMonedum cMonedum)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.CMoneda.Add(cMonedum);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cMonedum);
        }

        // GET: CMonedums/Edit/5
        public ActionResult Edit(int? id)
        {
            var viewModel = _context.CMoneda.Find(id); // Crea una instancia del modelo de vista
            return View(viewModel);
        }

        // POST: CMonedums/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CMonedum cMonedum)
        {
            if (id != cMonedum.Idmoneda)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cMonedum);
                    _context.SaveChanges();

                    return RedirectToAction("Details", new { id = cMonedum.Idmoneda });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cMonedum);
        }

        // GET: CMonedums/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null || _context.CMoneda == null)
            {
                return NotFound();
            }

            var cMonedum = _context.CMoneda.FirstOrDefault(m => m.Idmoneda == id);
            if (cMonedum == null)
            {
                return NotFound();
            }

            return View(cMonedum);
        }

        // POST: CMonedums/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var cMonedum = _context.CMoneda.Find(id);
                if (cMonedum == null)
                {
                    return NotFound();
                }

                _context.CMoneda.Remove(cMonedum);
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
