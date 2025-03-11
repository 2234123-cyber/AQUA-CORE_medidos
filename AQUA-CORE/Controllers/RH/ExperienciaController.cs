using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class ExperienciaController : Controller
    {
        private readonly IRepositorioExperiencia _repositorioExperiencia;
        private readonly IRepositorioEmpleado _repositorioEmpleado;

        public ExperienciaController(IRepositorioExperiencia repositorioExperiencia, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioExperiencia = repositorioExperiencia;
            _repositorioEmpleado = repositorioEmpleado;
        }

        // GET: ExperienciaController
        [HttpGet("RH/Experiencia/Experiencia")]
        public async Task<IActionResult> Experiencia(int? page, int id)
        {
            var experiencias = await _repositorioExperiencia.ObtenerListado(id);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedExperiencias = experiencias
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(experiencias.Count() / (double)pageSize);

            return View(pagedExperiencias);
        }

        // GET: ExperienciaController/Details/5
        [HttpGet("~/Experiencia/Details/{id_experiencia}")]
        public async Task<IActionResult>Details(int id_experiencia)
        {
            var experiencia = await _repositorioExperiencia.ObtenerDetalleAsync(id_experiencia);

            if (experiencia == null)
            {
                return NotFound();
            }

            return View(experiencia);
        }

        // GET: ExperienciaController/Create
        [HttpGet("RH/Experiencia/Create")]
        public ActionResult Create(int id_empleado)
        {
            Experiencia experiencia = new Experiencia();
            experiencia.id_empleado = id_empleado;
            return View(experiencia);
        }

        // POST: ExperienciaController/Create
        [HttpPost("RH/Experiencia/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Experiencia experiencia)
        {
            try
            {
                await _repositorioExperiencia.CrearAsync(experiencia);
                return RedirectToAction("Experiencia", new { id = experiencia.id_empleado });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la experiencia: {ex.Message}");
                return View(experiencia);
            }
        }

        // GET: ExperienciaController/Delete/5
        [HttpGet("~/Experiencia/Delete/{id_experiencia}")]
        public async Task<IActionResult> Delete(int id_experiencia)
        {
            var experiencia = await _repositorioExperiencia.ObtenerDetalleAsync(id_experiencia);
            if (experiencia == null)
            {
                return NotFound();
            }
            return View(experiencia);
        }

        // POST: ExperienciaController/Delete/5
        [HttpPost("~/Experiencia/Delete/{id_experiencia}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_experiencia, IFormCollection collection)
        {
            try
            {
                await _repositorioExperiencia.Eliminar(id_experiencia);
                return RedirectToAction(nameof(Experiencia));
            }
            catch
            {
                return View();
            }
        }

        // GET: ExperienciaController/Edit/5
        [HttpGet("~/Experiencia/Edit/{id_experiencia}")]
        public async Task<IActionResult> Edit(int id_experiencia)
        {
            var experiencia = await _repositorioExperiencia.ObtenerPorIdAsync(id_experiencia);
            if (experiencia == null)
            {
                return NotFound();
            }

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(experiencia.id_empleado);
            if (empleado == null)
            {
                return NotFound();
            }

            var model = new Experiencia
            {
                id_experiencia = experiencia.id_experiencia,
                empresa = experiencia.empresa,
                puesto = experiencia.puesto,
                fecha_inicio = experiencia.fecha_inicio,
                fecha_fin = experiencia.fecha_fin,
                descripcion = experiencia.descripcion,
                contacto_referencia = experiencia.contacto_referencia,
                telefono_referencia = experiencia.telefono_referencia,
                email_referencia = experiencia.email_referencia,
                tipo_contrato = experiencia.tipo_contrato,
                motivo_salida = experiencia.motivo_salida,
                documento = experiencia.documento,
                verificado = experiencia.verificado,
                observaciones_jefe = experiencia.observaciones_jefe,
                id_empleado = empleado.id_empleado,
            };

            return View(model);
        }

        // POST: ExperienciaController/Edit/5
        [HttpPost("~/Experiencia/Edit/{id_experiencia}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id_experiencia, Experiencia experiencias)
        {
            try
            {
                var Existente = await _repositorioExperiencia.ObtenerPorIdAsync(id_experiencia);
                if (Existente == null)
                {
                    return NotFound();
                }

                if (id_experiencia != experiencias.id_experiencia)
                {
                    return NotFound();
                }

                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(experiencias.id_empleado);
                if (empleado == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioExperiencia.ModificarAsync(experiencias);
                    return RedirectToAction(nameof(Experiencia), new { id = empleado.id_empleado });
                }

                return View(experiencias);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la experiencia: {ex.Message}");
                return View(experiencias);
            }
        }
    }
}
