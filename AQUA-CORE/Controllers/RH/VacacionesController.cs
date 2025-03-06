using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class VacacionesController : Controller
    {
       
    
        private readonly IRepositorioVacaciones _repositorioVacaciones;

        public VacacionesController(IRepositorioVacaciones repositorioVacaciones)
        {
            _repositorioVacaciones = repositorioVacaciones;
        }

        // Ver listado de permisos con paginación
        [HttpGet("RH/Vacaciones/Vacaciones")]
        public async Task<IActionResult> Vacaciones(int? page, int id_empleado)
        {
            var permisos = await _repositorioVacaciones.ObtenerListado(id_empleado);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedPermisos = permisos
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(permisos.Count() / (double)pageSize);

            return View(pagedPermisos);
        }

        // Crear un nuevo permiso
        [HttpGet("~/Vacaciones/Create")]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost("~/Vacaciones/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(vacaciones permiso)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioVacaciones.CrearAsync(permiso);
                    return RedirectToAction(nameof(Vacaciones)); // Redirige al listado de permisos
                }
                return View(permiso);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear nuevo permiso: {ex.Message}");
                return View(permiso);
            }
        }

        // Editar un permiso
        [HttpGet("Vacaciones/Edit/{id_permiso}")]
        public async Task<IActionResult> Edit(int id_permiso)
        {
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id_permiso);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }

        [HttpPost("Vacaciones/Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(vacaciones permiso)
        {
            try
            {
                await _repositorioVacaciones.ModificarAsync(permiso);
                return RedirectToAction(nameof(Vacaciones));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el permiso: {ex.Message}");
                return View(permiso);
            }
        }

        // Eliminar un permiso
        [HttpGet("RH/Vacaciones/Delete/{id_permiso}")]
        public async Task<IActionResult> Delete(int id_permiso)
        {
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id_permiso);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }

        // POST: Eliminar un permiso
        [HttpPost("RH/Vacaciones/Delete/{id_permiso}")]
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

        [HttpPost("RH/Vacaciones/Details/{id_permiso}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Details(int id_permiso)
        {
            var descuento = await _repositorioVacaciones.ObtenerDetalleAsync(id_permiso);
            if (descuento == null)
            {
                return NotFound();
            }
            return View(descuento);
        }

        
    }
}


 
