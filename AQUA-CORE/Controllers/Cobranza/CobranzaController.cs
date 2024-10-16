using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Cobranza
{
    public class CobranzaController : Controller
    {
        // GET: CobranzaController
        [HttpGet("Cobranza/Index")]
        public ActionResult Index()
        {
            return View();
        }

        // GET: CobranzaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CobranzaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CobranzaController/Create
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

        // GET: CobranzaController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CobranzaController/Edit/5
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

        // GET: CobranzaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CobranzaController/Delete/5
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
