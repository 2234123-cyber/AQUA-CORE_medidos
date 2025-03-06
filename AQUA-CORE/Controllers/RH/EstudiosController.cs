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
        public EstudiosController(IRepositorioEstudios repositorioEstudios)
        {

            _repositorioEstudios = repositorioEstudios;
        }



        [HttpGet("RH/Estudios/Estudios")]

        public async Task<IActionResult> Estudios(int? page, int id_estudio)
        {
            var estudio = await _repositorioEstudios.ObtenerListado(id_estudio);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedpuesto = estudio
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(estudio.Count() / (double)pageSize);

            return View(pagedpuesto);
        }


        [HttpGet("~/Estudios/Create")]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost("~/Estudios/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Estudios estudio)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioEstudios.CrearAsync(estudio);
                    return RedirectToAction(nameof(Index)); // Esto redirige al índice o listado
                }
                return View(estudio);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear Nuevo estudio: {ex.Message}");
                return View(estudio);
            }
        }


        [HttpGet("Estudios/Editar/{id_empleado}")]
        public async Task<IActionResult> Editar(int id_empleado)
        {
            var listaestado = await _repositorioEstudios.ObtenerListado(id_empleado);
            ViewBag.IDEstado = listaestado;
            var Empleado = await _repositorioEstudios.ObtenerDetalleAsync(id_empleado);
            if (Empleado == null)
            {
                return NotFound();
            }
            return View(Empleado);
        }

        [HttpPost("Estudios/Editar/{id_empleado}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar( Estudios estudio)
        {

            try
            {
                await _repositorioEstudios.ModificarAsync(estudio);
                return RedirectToAction(nameof(Estudios));
            }
            catch
            {
                return View();
            }
        }




        [HttpGet("RH/Puestos/Eliminar/{id_estudio}")]
        public async Task<IActionResult> Delete(int id_estudio)
        {
            var curso = await _repositorioEstudios.ObtenerDetalleAsync(id_estudio);
            if (curso == null)
            {
                return NotFound();
            }
            return View(curso);
        }

        // POST: CursosController/Delete/5
        [HttpPost("RH/Puestos/Eliminar/{id_estudio}")]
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


        public async Task<IActionResult> Edit(int id)
        {
            var descuento = await _repositorioEstudios.ObtenerDetalleAsync(id);
            if (descuento == null)
            {
                return NotFound();
            }
            return View(descuento);
        }

        // POST: DescuentosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Estudios estudios)
        {
            try
            {
                if (id != estudios.id_estudio)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioEstudios.ModificarAsync(estudios);
                    return RedirectToAction(nameof(Index));
                }
                return View(estudios);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el estudio: {ex.Message}");
                return View(estudios);
            }
        }
    }
}
