using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class VacacionesController : Controller
    {
       
    
        private readonly IRepositorioVacaciones _repositorioVacaciones;
        private readonly IRepositorioEmpleado _repositorioEmpleado;

        public VacacionesController(IRepositorioVacaciones repositorioVacaciones, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioVacaciones = repositorioVacaciones;
            _repositorioEmpleado = repositorioEmpleado;
        }

        // Ver listado de permisos con paginación
        [HttpGet("RH/Vacaciones/Vacaciones")]
        public async Task<IActionResult> Vacaciones(int? page, int id)
        {
            var permisos = await _repositorioVacaciones.ObtenerListado(id);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedPermisos = permisos
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(permisos.Count() / (double)pageSize);

            return View(pagedPermisos);
        }

        // Crear un nuevo permiso
        [HttpGet("~/Vacaciones/Create")]
        public ActionResult Create( int id_empleado)
        {
            vacaciones permiso = new vacaciones();
            permiso.id_empleado = id_empleado;
            return View(permiso);
        }

        [HttpPost("~/Vacaciones/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(vacaciones permiso)
        {
            try
            {
                await _repositorioVacaciones.CrearAsync(permiso);
                return RedirectToAction("Vacaciones", new { id = permiso.id_empleado });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear nuevo permiso: {ex.Message}");
                return View(permiso);
            }
        }


        // Acción GET para editar las vacaciones
        [HttpGet("~/Vacaciones/Edit/{id_permiso}")]
        public async Task<IActionResult> Edit(int id_permiso)
        {
            // Obtener el permiso de vacaciones desde el repositorio usando el id_permiso
            var permiso = await _repositorioVacaciones.ObtenerPorIdAsync(id_permiso);
            if (permiso == null)
            {
                return NotFound();
            }

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(permiso.id_empleado);
            if (empleado == null)
            {
                return NotFound();
            }

           
            var model = new vacaciones
            {
                id_permiso = permiso.id_permiso,
                tipo = permiso.tipo,
                fecha_solicitada = permiso.fecha_solicitada,
                fecha_inicio = permiso.fecha_inicio,
                fecha_fin = permiso.fecha_fin,
                estado = permiso.estado,
                goce_sueldo = permiso.goce_sueldo,
                id_empleado = permiso.id_empleado 
            };

            return View(model);
        }

        [HttpPost("~/Cursos/Edit/{id_permiso}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id_permiso, vacaciones permisos)
        {
            try
            {
                var curso = await _repositorioVacaciones.ObtenerPorIdAsync(id_permiso);
                if (curso == null)
                {
                    return NotFound();
                }

                if (id_permiso != permisos.id_permiso)
                {
                    return NotFound();
                }


                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(permisos.id_empleado);
                if (empleado == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioVacaciones.ModificarAsync(permisos);
                    return RedirectToAction(nameof(Index), new { id = empleado.id_empleado });
                }

                return View(permisos);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el curso: {ex.Message}");
                return View(permisos);
            }
        }



        // Eliminar un permiso
        [HttpGet("~/Vacaciones/Delete/{id_permiso}")]
        public async Task<IActionResult> Delete(int id_permiso)
        {
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id_permiso);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }

       
        [HttpPost("~/Vacaciones/Delete/{id_permiso}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_permiso, IFormCollection collection)
        {
            try
            {
                await _repositorioVacaciones.Eliminar(id_permiso);
                return RedirectToAction(nameof(Vacaciones));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el permiso: {ex.Message}");
                return View();
            }
        }

        [HttpGet("~/Cursos/Detalles/{id_permiso}")]
        public async Task<IActionResult> Details(int id_permiso)
        {
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id_permiso);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }

        
    }
}


 
