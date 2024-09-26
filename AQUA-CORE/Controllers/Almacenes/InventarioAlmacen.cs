using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Almacenes
{
    public class InventarioAlmacen : Controller
    {
        // GET: InventarioAlmacen
        public ActionResult Index()
        {
            return View();
        }

        // GET: InventarioAlmacen/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: InventarioAlmacen/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: InventarioAlmacen/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InventarioAlmacen/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: InventarioAlmacen/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InventarioAlmacen/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InventarioAlmacen/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
