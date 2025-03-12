using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class EstudiosController : Controller
    {
        private readonly IRepositorioEstudios _repositorioEstudios;
        private readonly IRepositorioEmpleado _repositorioEmpleado;
        public EstudiosController(IRepositorioEstudios repositorioEstudios, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioEmpleado = repositorioEmpleado;
            _repositorioEstudios = repositorioEstudios;
        }



        [HttpGet("RH/Estudios/Estudios")]

        public async Task<IActionResult> Estudios(int? page, int id)
        {
            var estudio = await _repositorioEstudios.ObtenerListado(id);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedpuesto = estudio
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(estudio.Count() / (double)pageSize);

            return View(pagedpuesto);
        }


        [HttpGet("~/Estudios/Create")]
        public ActionResult Create(int id_empleado)
        {
            Estudios estudio = new Estudios();
            estudio.id_empleado = id_empleado;
            return View(estudio);
        }

        [HttpPost("~/Estudios/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Estudios estudio)
        {
            try
            {
                 await _repositorioEstudios.CrearAsync(estudio);
                return RedirectToAction("Estudios", new { id= estudio.id_empleado}); 
             
               
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear Nuevo estudio: {ex.Message}");
                return View(estudio);
            }
        }

        [HttpGet("~/Estudios/Edit/{id_estudio}")]
        public async Task<IActionResult> Edit(int id_estudio)
        {
            var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id_estudio);
            if (estudio == null)
            {
                return NotFound();
            }

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(estudio.id_empleado);
            if (empleado == null)
            {
                return NotFound();
            }

            var model = new Estudios
            {
                id_estudio = estudio.id_estudio,  // Asegúrate de que esta propiedad esté correctamente asignada
                institucion = estudio.institucion,
                tipo_estudio = estudio.tipo_estudio,
                carrera = estudio.carrera,
                grado_obtenido = estudio.grado_obtenido,
                fecha_inicio = estudio.fecha_inicio,
                fecha_fin = estudio.fecha_fin,
                titulado = estudio.titulado,
                num_cedula = estudio.num_cedula,
                promedio = estudio.promedio,
                documento = estudio.documento,
                observaciones = estudio.observaciones,
                id_empleado = empleado.id_empleado,
            };

            return View(model);
        }

        [HttpPost("~/Estudios/Edit/{id_estudio}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Edit(int id_estudio, Estudios estudios)
        {
            try
            {
                var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id_estudio);
                if (estudio == null)
                {
                    return NotFound();
                }

                if (id_estudio != estudios.id_estudio)
                {
                    return NotFound();
                }

                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(estudios.id_empleado);
                if (empleado == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioEstudios.ModificarAsync(estudios);
                    return RedirectToAction(nameof(Estudios), new { id = empleado.id_empleado });
                }

                return View(estudios);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el estudio: {ex.Message}");
                return View(estudios);
            }
        }



        [HttpGet("~/Estudios/Delete/{id_estudio}")]
        public async Task<IActionResult>Delete(int id_estudio)
        {
            var estudio = await _repositorioEstudios.ObtenerDetalleAsync(id_estudio);
            if (estudio == null)
            {
                return NotFound();
            }
            return View(estudio);
        }

        // POST: CursosController/Delete/5
        [HttpPost("~/Estudios/Delete/{id_estudio}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_estudio, IFormCollection collection)
        {
            try
            {
                await _repositorioEstudios.Eliminar(id_estudio);
                return RedirectToAction(nameof(Estudios));
            }
            catch
            {
                return View();
            }
        }


        [HttpGet("~/Estudios/Details/{id_estudio}")]
        public async Task<IActionResult>Details(int id_estudio)
        {
            // Obtener el curso según el ID
            var curso = await _repositorioEstudios.ObtenerDetalleAsync(id_estudio);

            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }



    }
}
