using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.ordenes
{
    public class IRepositorioCBanco : Controller
    {
        // GET: IRepositorioCBanco
        public ActionResult Index()
        {
            return View();
        }

        // GET: IRepositorioCBanco/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: IRepositorioCBanco/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: IRepositorioCBanco/Create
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

        // GET: IRepositorioCBanco/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: IRepositorioCBanco/Edit/5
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

        // GET: IRepositorioCBanco/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: IRepositorioCBanco/Delete/5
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
