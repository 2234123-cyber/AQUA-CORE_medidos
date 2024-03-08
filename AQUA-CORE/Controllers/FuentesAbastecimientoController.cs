using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class FuentesAbastecimientoController : Controller
    {

        private readonly IRepositorioFuentesAbastecimiento repositoriofuentesabastecimiento;

        public FuentesAbastecimientoController(IRepositorioFuentesAbastecimiento repoitoriofuentesabastecimiento)
        {

            this.repositoriofuentesabastecimiento = repoitoriofuentesabastecimiento;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoFuentesAbastecimiento = await repositoriofuentesabastecimiento.ObtenerListado();

            var ElementosPag = listadoFuentesAbastecimiento.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoFuentesAbastecimiento.OrderBy(e => e.id_fuente).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(FuentesAbastecimiento modeloFuentesAbastecimiento)
        {
            if (!ModelState.IsValid)
            {

                return View(modeloFuentesAbastecimiento);
                
            }

            
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            repositoriofuentesabastecimiento.CrearAsync(modeloFuentesAbastecimiento);

            return RedirectToAction("Index");
        }

    }
}
