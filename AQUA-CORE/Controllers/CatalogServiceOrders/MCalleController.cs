using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.Style;

namespace AQUA_CORE.Controllers.CatalogServiceOrders
{
    public class MCalleController : Controller
    {
        private readonly IRepositorioMCalle _RepositorioMCalle;

        public MCalleController(IRepositorioMCalle RepositorioMCalle )
        {
            _RepositorioMCalle = RepositorioMCalle;        }

        // GET: MCalleController
        List<MCalle> listaDeProductos;
        public async Task<IActionResult> Index(int? page)
        {
            var calle = await _RepositorioMCalle.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedPaise = calle
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(calle.Count() / (double)pageSize);

            return View(pagedPaise);
        }
        // GET: MCalleController/Details/5
        // GET: CPaises/Create
        public async Task<IActionResult> Create()
        {

            return View();
        }
        // POST: CPaises/Create

        [HttpPost]
        public async Task<IActionResult> Create(MCalle MCalle)
        {
            if (!ModelState.IsValid)
            {
                return View(MCalle);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _RepositorioMCalle.CrearAsync(MCalle);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _RepositorioMCalle.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MCalle modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.id_materialcalle)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await _RepositorioMCalle.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _RepositorioMCalle.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _RepositorioMCalle.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: CPaises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _RepositorioMCalle.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _RepositorioMCalle.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }
    }
}
