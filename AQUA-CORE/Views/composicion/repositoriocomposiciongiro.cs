using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Views.composicion
{
    public class repositoriocomposiciongiro : Controller
    {
        // GET: repositoriocomposiciongiro
        public ActionResult Index()
        {
            return View();
        }

        // GET: repositoriocomposiciongiro/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: repositoriocomposiciongiro/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: repositoriocomposiciongiro/Create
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

        // GET: repositoriocomposiciongiro/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: repositoriocomposiciongiro/Edit/5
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

        // GET: repositoriocomposiciongiro/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: repositoriocomposiciongiro/Delete/5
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
