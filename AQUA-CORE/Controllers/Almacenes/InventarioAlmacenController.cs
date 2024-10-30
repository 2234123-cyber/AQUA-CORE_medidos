using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Compras;
using AQUA_CORE.Servicios.Inventario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Almacenes
{
    public class InventarioAlmacenController : Controller
    {
        private readonly IRepositorioMovimientosKardex _repositorioMovimientosKardex;
        private readonly IRepositorioInventario _RepositorioInventario;

        public InventarioAlmacenController(IRepositorioMovimientosKardex RepositorioMovimientosKardex, IRepositorioInventario RepositorioInventario)
        {

            this._repositorioMovimientosKardex = RepositorioMovimientosKardex;
            this._RepositorioInventario = RepositorioInventario;


        }

        [HttpGet("InventarioAlmacen/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _RepositorioInventario.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.Id).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> KardexMovimientos(int idConcepto, int idAlmacen, int page = 1, int pageSize = 10)
        {
            try
            {
                // Obtener listado de movimientos
                var listadoMovimientos = await _repositorioMovimientosKardex.ObtenerListado(idConcepto, idAlmacen);

                // Asignar las descripciones de Concepto y Almacen para mostrar en la vista
                if (listadoMovimientos.Any())
                {
                    ViewBag.Concepto = listadoMovimientos.First().DescripcionConcepto;
                    ViewBag.Almacen = listadoMovimientos.First().NombreAlmacen;
                }

                // Paginación: seleccionar elementos de la página actual
                var elementosPaginados = listadoMovimientos
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Calcular el número total de elementos y páginas
                int count = listadoMovimientos.Count(); // Total de elementos
                ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
                ViewBag.CurrentPage = page;

                return View(elementosPaginados);
            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine($"Error al obtener movimientos del Kardex: {ex.Message}");
                return View("Error");
            }
        }




        // GET: InventarioAlmacen/Details/5
        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(InventarioAlmacen modeloInventarioAlmacen)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloInventarioAlmacen);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _RepositorioInventario.Agregar(modeloInventarioAlmacen);

            return RedirectToAction("Index");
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
