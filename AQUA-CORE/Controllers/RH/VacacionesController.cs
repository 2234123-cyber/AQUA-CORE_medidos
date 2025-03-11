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


        [HttpGet("RH/Vacaciones/Vacaciones")]
        public async Task<IActionResult> Vacaciones()
        {
            var permisos = await _repositorioVacaciones.ObtenerListado();
            return View(permisos);
        }
      
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(vacaciones vacacion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioVacaciones.CrearAsync(vacacion);
                    return RedirectToAction(nameof(Vacaciones));
                }
                return View(vacacion);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el permiso: {ex.Message}");
                return View(vacacion);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
           
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }
           
           
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, vacaciones permisos)
        {
            try
            {
               
                if (id != permisos.id_permiso)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioVacaciones.ModificarAsync(permisos);
                    return RedirectToAction(nameof(Vacaciones));
                }

                return View(permisos);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el permiso: {ex.Message}");
                return View(permisos);
            }
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioVacaciones.Eliminar(id);
                return RedirectToAction(nameof(Vacaciones));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el permiso: {ex.Message}");
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }

        
    }
}


 
