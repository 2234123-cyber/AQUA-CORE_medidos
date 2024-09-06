using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Compras
{
    public class GetConceptos : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddCarrito(IFormCollection coleccion, string searchString = "")
        {
            ViewBag.searchString = searchString;
            decimal cantidad = decimal.Parse(coleccion["Cantidad"]);
            int id = int.Parse(coleccion["id"]);

            return RedirectToAction("Index", new { searchString = ViewBag.searchString });
        }

        public IActionResult ConceptosAgregados()
        {

            return View();
        }
    }
}
