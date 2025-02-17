using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Cobranza
{
    public class CBancoController : Controller
    {
        // GET: CBancoController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CBancoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CBancoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CBancoController/Create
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

        // GET: CBancoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CBancoController/Edit/5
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

        // GET: CBancoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CBancoController/Delete/5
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
