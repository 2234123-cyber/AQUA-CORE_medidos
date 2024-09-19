using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class CMoneda : Controller
    {






        // GET: CMoneda
        public ActionResult Index()
        {
            return View();
        }





        // GET: CMoneda/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }




        // GET: CMoneda/Create
        public ActionResult Create()
        {
            return View();
        }




        // POST: CMoneda/Create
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




        // GET: CMoneda/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }




        // POST: CMoneda/Edit/5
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




        // GET: CMoneda/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }




        // POST: CMoneda/Delete/5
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
