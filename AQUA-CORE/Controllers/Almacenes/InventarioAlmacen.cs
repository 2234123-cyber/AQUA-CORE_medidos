using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Compras;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Almacenes
{
    public class InventarioAlmacen : Controller
    {
        private readonly IRepositorioMovimientosKardex _repositorioMovimientosKardex;

        public InventarioAlmacen(IRepositorioMovimientosKardex RepositorioMovimientosKardex)
        {

            this._repositorioMovimientosKardex = RepositorioMovimientosKardex;
          
        }


        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioMovimientosKardex.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDMovimiento).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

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
