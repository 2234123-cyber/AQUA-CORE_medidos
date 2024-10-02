using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Repositories;

namespace AQUA_CORE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeclaracionesController : ControllerBase
    {
        private readonly IDeclaracionesRepository repositorioDeclaraciones;

        // Constructor que inyecta el repositorio de declaraciones
        public DeclaracionesController(IDeclaracionesRepository repositorioDeclaraciones)
        {
            repositorioDeclaraciones = repositorioDeclaraciones;
        }

        // Método para obtener el listado de declaraciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Declaraciones>>> ObtenerListado()
        {
            var declaraciones = await  repositorioDeclaraciones.ObtenerListado();
            return Ok(declaraciones);
        }

        // Método para obtener una declaración por ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Declaraciones>> ObtenerPorId(int id)
        {
            var declaracion = await repositorioDeclaraciones.ObtenerPorId(id);
            if (declaracion == null)
            {
                return NotFound();
            }
            return Ok(declaracion);
        }

        // Método para agregar una nueva declaración
        [HttpPost]
        public async Task<ActionResult> Agregar([FromBody] Declaraciones declaracion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await repositorioDeclaraciones.Agregar(declaracion);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = declaracion.IdDeclaraciones }, declaracion);
        }

        // Método para actualizar una declaración existente
        [HttpPut("{id}")]
        public async Task<ActionResult> Actualizar(int id, [FromBody] Declaraciones declaracion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != declaracion.IdDeclaraciones)
            {
                return BadRequest("El ID en la URL y en el cuerpo no coinciden.");
            }

            var existe = await repositorioDeclaraciones.ObtenerPorId(id);
            if (existe == null)
            {
                return NotFound();
            }

            await repositorioDeclaraciones.Actualizar(declaracion);
            return NoContent();
        }
    }
}
