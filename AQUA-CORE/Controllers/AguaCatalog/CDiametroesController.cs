using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.AguaCatalaog
{
    public class CDiametroesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        private List<CDiametro> listaDeDiametros = new(); // Inicializamos la lista

        public CDiametroesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CDiametroes
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listaDeDiametros = _context.CDiametros.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var diametros = listaDeDiametros.Skip((page - 1) * pageSize).Take(pageSize);

            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CDiametros.OrderBy(e => e.Iddiam).Count(); // Total number of elements

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(diametros);
            //Paginación
        }

        // GET: CDiametroes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CDiametros == null)
            {
                return NotFound();
            }

            var cDiametro = await _context.CDiametros
                .FirstOrDefaultAsync(m => m.Iddiam == id);
            if (cDiametro == null)
            {
                return NotFound();
            }

            return View(cDiametro);
        }

        // GET: CDiametroes/Create
        public ActionResult Create()
        {
            var viewModelDiametro = new CDiametro(); // Crea una instancia del modelo de vista
            return View(viewModelDiametro); // Pasa el modelo de vista a la vista
        }

        // POST: CDiametroes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CDiametro cDiametro)
        {
            //comentario GitHub
            if (ModelState.IsValid)
            {
                try
                {
                    _context.CDiametros.Add(cDiametro);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cDiametro);
        }

        // GET: CDiametroes/Edit/5
        public ActionResult Edit(int id)
        {
            var viewModel = _context.CDiametros.Find(id); // Crea una instancia del modelo de vista
            return View(viewModel);
        }

        // POST: CDiametroes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CDiametro cDiametro)
        {
            if (id != cDiametro.Iddiam)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cDiametro);
                    _context.SaveChanges();

                    return RedirectToAction("Details", new { id = cDiametro.Iddiam });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al intentar guardar los datos: " + ex.Message);
                }
            }
            return View(cDiametro);
        }

        // GET: CDiametroes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cDiametro = _context.CDiametros.FirstOrDefault(m => m.Iddiam == id);
            if (cDiametro == null)
            {
                return NotFound();
            }

            return View(cDiametro);
        }

        // POST: CDiametroes/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var cDiametro = _context.CDiametros.Find(id);
                if (cDiametro == null)
                {
                    return NotFound();
                }

                _context.CDiametros.Remove(cDiametro);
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
