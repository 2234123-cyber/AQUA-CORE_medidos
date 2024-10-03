using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

using AQUA_CORE.Servicios.Administracion;

namespace AQUA_CORE.Controllers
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
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var declaraciones = await _repositorioDeclaraciones.ObtenerListadoAsync();
            var ElementosPag = declaraciones.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = declaraciones.OrderBy(e => e.tipo).ThenBy(s=>s.Nombre).Count(); // Total number of elements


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
        public IActionResult Agregar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(Declaraciones declaracion)
        {
            if (!ModelState.IsValid)
            {
                return View(declaracion);
            }

            await _repositorioDeclaraciones.CrearAsync(declaracion);
            return RedirectToAction(nameof(Index));
        }

        // Método para actualizar una declaración existente
        [HttpGet("{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var declaracion = await _repositorioDeclaraciones.ObtenerDetalleAsync(id);
            if (declaracion == null)
            {
                return NotFound();
            }
            return View(declaracion);
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> Edit(int id, Declaraciones declaracion)
        {
            if (!ModelState.IsValid)
            {
                return View(declaracion);
            }

            if (id != declaracion.iddeclaraciones)
            {
                return BadRequest("El ID en la URL y en el cuerpo no coinciden.");
            }

            await _repositorioDeclaraciones.ModificarAsync(declaracion);
            return RedirectToAction(nameof(Index));
        }
    }
}
