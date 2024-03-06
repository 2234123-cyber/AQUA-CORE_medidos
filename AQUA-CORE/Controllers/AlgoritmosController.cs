using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class AlgoritmosController : Controller
    {

        private readonly IRepositorioAlgoritmos repositorioalgoritmos;

        public AlgoritmosController(IRepositorioAlgoritmos repoitorioalgoritmos) 
        { 

            this.repositorioalgoritmos = repoitorioalgoritmos;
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
            repositorioalgoritmos.CrearAsync(modeloAlgoritmos);

            return RedirectToAction("Index");
        }

    }
}
