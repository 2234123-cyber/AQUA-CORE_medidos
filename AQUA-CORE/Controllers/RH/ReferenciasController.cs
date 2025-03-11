using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class ReferenciasController : Controller
    {
        private readonly IRepositorioReferencias _repositorioreferencia;
        private readonly IRepositorioEmpleado _repositorioEmpleado;
        public ReferenciasController(IRepositorioReferencias repositorioreferencia,IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioreferencia = repositorioreferencia;
            _repositorioEmpleado = repositorioEmpleado;
        }

        [HttpGet("RH/Referencia/Referencia")]
        public async Task<IActionResult> Referencia(int? page, int id)
        {
            var referencia = await _repositorioreferencia.ObtenerListado(id);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedreferencia = referencia
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(referencia.Count() / (double)pageSize);

            return View(pagedreferencia);
        }

        [HttpGet("~/Referencias/Details/{id_referencia}")]
        public async Task<IActionResult> Details(int id_referencia)
        {
            // Obtener el curso según el ID
            var referencia = await _repositorioreferencia.ObtenerDetalleAsync(id_referencia);

            if (referencia == null)
            {
                return NotFound();
            }

            return View(referencia);
        }

        // GET: CursosController/Create
        [HttpGet("RH/Referencias/Create")]
        public ActionResult Create(int id_empleado)
        {
          
            Referencia referencia = new Referencia();
            referencia.id_empleado = id_empleado;
            return View(referencia);
        }

        // POST: CursosController/Create
        [HttpPost("RH/Referencias/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Referencia re)
        {
            try
            {
                 await _repositorioreferencia.CrearAsync(re);
                return RedirectToAction("Referencia", new { id = re.id_empleado});
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la referencia: {ex.Message}");
                return View(re);
            }
        }






        [HttpGet("~/Referencias/Delete/{id_referencia}")]
        public async Task<IActionResult> Delete(int id_referencia)
        {
            var re = await _repositorioreferencia.ObtenerDetalleAsync(id_referencia);
            if (re == null)
            {
                return NotFound();
            }
            return View(re);
        }

        // POST: CursosController/Delete/5
        [HttpPost("~/Referencias/Delete/{id_referencia}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_referencia, IFormCollection collection)
        {
            try
            {
                await _repositorioreferencia.EliminarAsync(id_referencia);
                return RedirectToAction(nameof(Referencia));
            }
            catch
            {
                return View();
            }
        }

        // Acción GET para editar
        [HttpGet("~/Referencias/Edit/{id_referencia}")]
        public async Task<IActionResult> Edit(int id_referencia)
        {
           
            var referencia = await _repositorioreferencia.ObtenerPorIdAsync(id_referencia);
            if (referencia == null)
            {
                return NotFound();
            }

            // Obtener el empleado relacionado con la referencia
            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(referencia.id_empleado);
            if (empleado == null)
            {
                return NotFound();
            }

           
            var model = new Referencia
            {
                id_referencia = referencia.id_referencia,
                tipo = referencia.tipo,
                nombre = referencia.nombre,
                edad = referencia.edad,
                dependiente = referencia.dependiente,
                id_empleado = referencia.id_empleado // Empleado relacionado
            };

            return View(model);
        }

        // Acción POST para editar
        [HttpPost("~/Referencias/Edit/{id_referencia}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id_referencia, Referencia referencia)
        {
            try
            {
                
                var referencias = await _repositorioreferencia.ObtenerPorIdAsync(id_referencia);
                if (referencias == null)
                {
                    return NotFound();
                }

               
                if (id_referencia != referencia.id_referencia)
                {
                    return NotFound();
                }

             
                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(referencia.id_empleado);
                if (empleado == null)
                {
                    return NotFound();
                }

              
                if (ModelState.IsValid)
                {
                    
                    await _repositorioreferencia.ModificarAsync(referencia);

                    return RedirectToAction(nameof(Referencia), new { id = empleado.id_empleado });
                }

               
                return View(referencia);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la referencia: {ex.Message}");
                return View(referencia);
            }
        }


    }

    
}
