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
        public async Task<IActionResult> Index()
        {
            var declaraciones = await _repositorioDeclaraciones.ObtenerListadoAsync();
            return View(declaraciones);
        }

        // Método para obtener una declaración por ID
        public async Task<IActionResult> Detalle(int id)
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
        public async Task<IActionResult> Editar(int id)
        {
            var declaracion = await _repositorioDeclaraciones.ObtenerDetalleAsync(id);
            if (declaracion == null)
            {
                return NotFound();
            }
            return View(declaracion);
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> Editar(int id, Declaraciones declaracion)
        {
            if (!ModelState.IsValid)
            {
                return View(declaracion);
            }

            if (id != declaracion.IdDeclaraciones)
            {
                return BadRequest("El ID en la URL y en el cuerpo no coinciden.");
            }

            await _repositorioDeclaraciones.ModificarAsync(declaracion);
            return RedirectToAction(nameof(Index));
        }
    }
}
