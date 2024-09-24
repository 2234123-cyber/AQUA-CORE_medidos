using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.CatalogServiceOrders
{
    public class CMaterialToma : Controller

    {

        private readonly IRepositorioToma _RepositorioMToma;

        public CMaterialToma(IRepositorioToma RepositorioMToma)
        {
            _RepositorioMToma = RepositorioMToma;

            }

        public async Task<IActionResult> Index(int? page)
        {
            var mtoma = await _RepositorioMToma.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedmtoma = mtoma
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(mtoma.Count() / (double)pageSize);

            return View(pagedmtoma);
        }

        // GET: CPaises/Create
        public async Task<IActionResult> Create()
        {

            return View();
        }
        // POST: CPaises/Create

        [HttpPost]
        public async Task<IActionResult> Create(MToma MToma)
        {
            if (!ModelState.IsValid)
            {
                return View(MToma);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _RepositorioMToma.CrearAsync(MToma);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _RepositorioMToma.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MToma modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.id_materialtoma)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await _RepositorioMToma.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _RepositorioMToma.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }


        // GET: CPaises/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _RepositorioMToma.ObtenerDetalleAsync(id);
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
                var sector = await _RepositorioMToma.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _RepositorioMToma.EliminarAsync(id);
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
