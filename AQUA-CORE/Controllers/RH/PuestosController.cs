using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class PuestosController : Controller
    {
        private readonly IRepositorioPuestos _repositoriopuestos;

        public PuestosController(IRepositorioPuestos repositoriopuestos)
        {

            _repositoriopuestos = repositoriopuestos;
        }

        // GET: CursosController
        [HttpGet("RH/Puestos/Puestos")]
        public async Task<IActionResult> Puestos(int? page, int id_puesto)
        {
            var puesto = await _repositoriopuestos.ObtenerListado(id_puesto);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedpuesto = puesto
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(puesto.Count() / (double)pageSize);

            return View(pagedpuesto);
        }

        [HttpGet("RH/Puestos/Create")]
        public ActionResult Create()
        {
            return View();
        }


        [HttpPost("RH/Puestos/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Puestos puestoss)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositoriopuestos.CrearAsync(puestoss);
                    return RedirectToAction(nameof(Index));
                }
                return View(puestoss);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
                return View(puestoss);
            }


        }


        [HttpGet("RH/Puestos/Eliminar/{id_puesto}")]
        public async Task<IActionResult> Delete(int id_puesto)
        {
            var curso = await _repositoriopuestos.ObtenerDetalleAsync(id_puesto);
            if (curso == null)
            {
                return NotFound();
            }
            return View(curso);
        }

        // POST: CursosController/Delete/5
        [HttpPost("RH/Puestos/Eliminar/{id_puesto}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_puesto, IFormCollection collection)
        {
            try
            {
                await _repositoriopuestos.Eliminar(id_puesto);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }



        [HttpGet("Estudios/Editar/{id_empleado}")]
        public async Task<IActionResult> Editar(int id_empleado)
        {
            var listaestado = await _repositoriopuestos.ObtenerListado(id_empleado);
            ViewBag.IDEstado = listaestado;
            var Empleado = await _repositoriopuestos.ObtenerDetalleAsync(id_empleado);
            if (Empleado == null)
            {
                return NotFound();
            }
            return View(Empleado);
        }

        [HttpPost("Estudios/Editar/{id_empleado}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Puestos puestos)
        {

            try
            {
                await _repositoriopuestos.ModificarAsync(puestos);
                return RedirectToAction(nameof(Estudios));
            }
            catch
            {
                return View();
            }
        }

    }
}
