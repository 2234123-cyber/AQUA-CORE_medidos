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
    public class CMaterialpeligrosoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CMaterialpeligroso> listaDeMaterialPeligroso = new(); // Inicializamos la lista


        public CMaterialpeligrosoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CMaterialpeligrosoes
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeMaterialPeligroso = _context.CMaterialpeligrosos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var materialpeligrosos = listaDeMaterialPeligroso.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CMaterialpeligrosos.OrderBy(e => e.IdmatP).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(materialpeligrosos);
            //Paginación
        }

        // GET: CMaterialpeligrosoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CMaterialpeligrosos == null)
            {
                return NotFound();
            }

            var cMaterialpeligroso = await _context.CMaterialpeligrosos
                .FirstOrDefaultAsync(m => m.IdmatP == id);
            if (cMaterialpeligroso == null)
            {
                return NotFound();
            }

            return View(cMaterialpeligroso);
        }

        // GET: CMaterialpeligrosoes/Create
        public ActionResult Create()
        {
            var viewModelMaterialPeligroso = new CMaterialpeligroso(); // Crea una instancia del modelo de vista
            return View(viewModelMaterialPeligroso); // Pasa el modelo de vista a la vista
        }

        // POST: CMaterialpeligrosoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CMaterialpeligroso cMaterialpeligroso)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.CMaterialpeligrosos.Add(cMaterialpeligroso);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cMaterialpeligroso);
        }

        // GET: CMaterialpeligrosoes/Edit/5
        public ActionResult Edit(int id)
        {
            var cMaterialpeligroso = _context.CMaterialpeligrosos.Find(id); // Crea una instancia del modelo de vista
            return View(cMaterialpeligroso);
        }

        // POST: CMaterialpeligrosoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CMaterialpeligroso cMaterialpeligroso)
        {
            if (id != cMaterialpeligroso.IdmatP)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cMaterialpeligroso);
                    _context.SaveChanges();

                    return RedirectToAction("Details", new { id = cMaterialpeligroso.IdmatP });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cMaterialpeligroso);
        }

        // GET: CMaterialpeligrosoes/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null || _context.CMaterialpeligrosos == null)
            {
                return NotFound();
            }

            var cMaterialpeligroso = _context.CMaterialpeligrosos.FirstOrDefault(m => m.IdmatP == id);
            if (cMaterialpeligroso == null)
            {
                return NotFound();
            }

            return View(cMaterialpeligroso);
        }

        // POST: CMaterialpeligrosoes/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var cMaterialpeligroso = _context.CMaterialpeligrosos.Find(id);
                if (cMaterialpeligroso == null)
                {
                    return NotFound();
                }

                _context.CMaterialpeligrosos.Remove(cMaterialpeligroso);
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
