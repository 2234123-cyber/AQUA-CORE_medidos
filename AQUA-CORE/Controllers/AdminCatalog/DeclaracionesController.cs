using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models;


using AQUA_CORE.Servicios.Administracion;


namespace AQUA_CORE.Controllers.AdminCatalog
{
    public class DeclaracionesController : Controller
    {
        private readonly IDeclaracionesRepositorio _repositorioDeclaraciones;

        // Constructor que inyecta el repositorio de declaraciones
        public DeclaracionesController(IDeclaracionesRepositorio repositorioDeclaraciones)
        {
            _repositorioDeclaraciones = repositorioDeclaraciones;
        }

        // Método para obtener el listado de declaraciones
        [HttpGet("Declaraciones/Index")]
        public async Task<IActionResult> Index(string sortOrder = "", string currentFilter = "", string searchString = "", int page = 1, int pageSize = 10)
        {
            var declaraciones = await _repositorioDeclaraciones.ObtenerListadoAsync();
            var ElementosPag = declaraciones.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = declaraciones.OrderBy(s => s.Nombre).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;


            return View(ElementosPag);
        }

        // Método para obtener una declaración por ID
        public async Task<IActionResult> Details(int id)
        {
            var declaracion = await _repositorioDeclaraciones.ObtenerDetalleAsync(id);
            if (declaracion == null)
            {
                return NotFound();
            }
            return View(declaracion);
        }

        // Método para agregar una nueva declaración
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Declaraciones declaracion)
        {
            if (!ModelState.IsValid)
            {
                return View(declaracion);
            }

            await _repositorioDeclaraciones.CrearAsync(declaracion);

            return RedirectToAction(nameof(Index));
        }

        // Método para actualizar una declaración existente
        [HttpGet("Declaraciones/Edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var declaracion = await _repositorioDeclaraciones.ObtenerDetalleAsync(id);
            if (declaracion == null)
            {
                return NotFound();
            }

            return View(declaracion);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Declaraciones declaracion)
        {
            if (!ModelState.IsValid)
            {
                return View(declaracion);
            }

           
            await _repositorioDeclaraciones.ModificarAsync(declaracion);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Declaraciones/Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var declaracion = await _repositorioDeclaraciones.ObtenerDetalleAsync(id);
            if (declaracion == null)
            {
                return NotFound();
            }
      
            return View(declaracion);
        }

        [HttpPost]
        public async Task<IActionResult> Delete( Declaraciones declaracion)
        {
           
            await _repositorioDeclaraciones.EliminarAsync(declaracion.iddeclaraciones);
            return RedirectToAction(nameof(Index));
        }
    }
}
