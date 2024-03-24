using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class AlgoritmosController : Controller
    {

        private readonly IRepositorioAlgoritmos repositorioalgoritmos;

        public AlgoritmosController(IRepositorioAlgoritmos repoitorioAlgoritmos)
        {

            this.repositorioalgoritmos = repoitorioAlgoritmos;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await repositorioalgoritmos.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.clave).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(Algoritmos modeloAlgoritmos)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmos);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            repositorioalgoritmos.CrearAsync(modeloAlgoritmos);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositorioalgoritmos.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, Algoritmos modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.clave)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await repositorioalgoritmos.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositorioalgoritmos.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }

        public async Task<IActionResult> Eliminar(string id)
        {
            try
            {
                var rutaDetalle = await repositorioalgoritmos.ObtenerDetalleAsync(id);
                if (rutaDetalle == null)
                {
                    return NotFound();
                }
                return View(rutaDetalle);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ConfirmarEliminacion(string idAlgoritmos)
        {
            try
            {
                var rutaDetalle = await repositorioalgoritmos.ObtenerDetalleAsync(idAlgoritmos);
                if (rutaDetalle == null)
                {
                    return NotFound();
                }
                return View(rutaDetalle);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("EliminarConfirmado")]
        public async Task<IActionResult> EliminarConfirmado(string id)
        {
            try
            {
                await repositorioalgoritmos.EliminarAsync(id);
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
    

