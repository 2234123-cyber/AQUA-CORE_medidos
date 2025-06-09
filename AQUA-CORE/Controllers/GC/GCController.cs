using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.GC
{
    public class GCController : Controller
    {
        // GET: GCController
        public ActionResult Index()
        {
            return View();
        }

        // GET: GCController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: GCController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: GCController/Create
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

        // GET: GCController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: GCController/Edit/5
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

        // GET: GCController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: GCController/Delete/5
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
