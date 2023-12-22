using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers
{
    public class CMeseController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CMese> listaDeMes = new(); // Inicializamos la lista

        public CMeseController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CMese
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeMes = _context.CMeses.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var meses = listaDeMes.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CMeses.OrderBy(e => e.Idmes).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(meses);
            //Paginación
        }

        // GET: CMese/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CMeses == null)
            {
                return NotFound();
            }

            var cMese = await _context.CMeses
                .FirstOrDefaultAsync(m => m.Idmes == id);
            if (cMese == null)
            {
                return NotFound();
            }

            return View(cMese);
        }

        // GET: CMese/Create
        public IActionResult Create()
        {
            var viewModelMes = new CMese(); // Crea una instancia del modelo de vista
            return View(viewModelMes); // Pasa el modelo de vista a la vista
        }

        // POST: CMese/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CMese cMese)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.CMeses.Add(cMese);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex) 
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cMese);
        }

        // GET: CMese/Edit/5
        public ActionResult Edit(int? id)
        {
            var viewModel = _context.CMeses.Find(id); // Crea una instancia del modelo de vista
            return View(viewModel);
        }

        // POST: CMese/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CMese cMese)
        {
            if (id != cMese.Idmes)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cMese);
                    _context.SaveChanges();

                    return RedirectToAction("Details", new { id = cMese.Idmes });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cMese);
        }

        // GET: CMese/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null || _context.CMeses == null)
            {
                return NotFound();
            }

            var cMese =  _context.CMeses.FirstOrDefault(m => m.Idmes == id);
            if (cMese == null)
            {
                return NotFound();
            }

            return View(cMese);
        }

        // POST: CMese/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var cMese = _context.CMeses.Find(id);
                if (cMese == null)
                {
                    return NotFound();
                }

                _context.CMeses.Remove(cMese);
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
