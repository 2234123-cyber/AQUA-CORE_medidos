using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class EvaluacionesController : Controller
    {
        private readonly IRepositorioEvaluaciones _repositorioEvaluaciones;
        private readonly IRepositorioEmpleado _repositorioEmpleado;

        public EvaluacionesController(IRepositorioEvaluaciones repositorioEvaluaciones, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioEvaluaciones = repositorioEvaluaciones;
            _repositorioEmpleado = repositorioEmpleado;
        }

        // GET: EvaluacionesController
        [HttpGet("RH/Evaluaciones/Evaluaciones")]
        public async Task<IActionResult> Evaluaciones(int? page, int id_puesto)
        {
            var evaluaciones = await _repositorioEvaluaciones.ObtenerListado(id_puesto);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedEvaluaciones = evaluaciones
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_puesto = id_puesto;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(evaluaciones.Count() / (double)pageSize);

            return View(pagedEvaluaciones);
        }

        // GET: EvaluacionesController/Details/5
        [HttpGet("~/Evaluaciones/Detalles/{id_evaluacion}")]
        public async Task<IActionResult> Details(int id_evaluacion)
        {
            // Obtener la evaluación según el ID
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id_evaluacion);

            if (evaluacion == null)
            {
                return NotFound();
            }

            return View(evaluacion);
        }

        // GET: EvaluacionesController/Create
        [HttpGet("RH/Evaluaciones/Create")]
        public ActionResult Create(int id_puesto)
        {
            Evaluaciones evaluacion = new Evaluaciones();
            evaluacion.id_puesto = id_puesto;
            return View(evaluacion);
        }

        // POST: EvaluacionesController/Create
        [HttpPost("RH/Evaluaciones/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evaluaciones evaluacion)
        {
            try
            {
                await _repositorioEvaluaciones.CrearAsync(evaluacion);
                return RedirectToAction("Evaluaciones", new { id_puesto = evaluacion.id_puesto });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la evaluación: {ex.Message}");
                return View(evaluacion);
            }
        }

        // GET: EvaluacionesController/Delete/5
        [HttpGet("~/Evaluaciones/Delete/{id_evaluacion}")]
        public async Task<IActionResult> Delete(int id_evaluacion)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id_evaluacion);
            if (evaluacion == null)
            {
                return NotFound();
            }
            return View(evaluacion);
        }

        // POST: EvaluacionesController/Delete/5
        [HttpPost("~/Evaluaciones/Delete/{id_evaluacion}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_evaluacion, IFormCollection collection)
        {
            try
            {
                await _repositorioEvaluaciones.Eliminar(id_evaluacion);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EvaluacionesController/Edit/5
        [HttpGet("~/Evaluaciones/Edit/{id_evaluacion}")]
        public async Task<IActionResult> Edit(int id_evaluacion)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerPorIdAsync(id_evaluacion);
            if (evaluacion == null)
            {
                return NotFound();
            }

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(evaluacion.id_puesto);
            if (empleado == null)
            {
                return NotFound();
            }

            var model = new Evaluaciones
            {
                id_evaluacion = evaluacion.id_evaluacion,
              
                id_supervisor = evaluacion.id_supervisor,
                fecha_evaluacion = evaluacion.fecha_evaluacion,
                comentario = evaluacion.comentario,
                calificacion_general = evaluacion.calificacion_general,
                trabajo_equipo = evaluacion.trabajo_equipo,
                responsabilidad = evaluacion.responsabilidad,
                innovacion = evaluacion.innovacion,
                recomendaciones = evaluacion.recomendaciones,
                candidato_ascenso = evaluacion.candidato_ascenso,
                id_puesto = evaluacion.id_puesto
            };

            return View(model);
        }

        // POST: EvaluacionesController/Edit/5
        [HttpPost("~/Evaluaciones/Edit/{id_evaluacion}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id_evaluacion, Evaluaciones evaluacion)
        {
            try
            {
                var evaluacionExistente = await _repositorioEvaluaciones.ObtenerPorIdAsync(id_evaluacion);
                if (evaluacionExistente == null)
                {
                    return NotFound();
                }

                if (id_evaluacion != evaluacion.id_evaluacion)
                {
                    return NotFound();
                }

                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(evaluacion.id_puesto);
                if (empleado == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioEvaluaciones.ModificarAsync(evaluacion);
                    return RedirectToAction(nameof(Index), new { id = empleado.id_empleado });
                }

                return View(evaluacion);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la evaluación: {ex.Message}");
                return View(evaluacion);
            }
        }
    }
}
