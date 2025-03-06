using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{
    public class ReferenciasController : Controller
    {
        private readonly IRepositorioReferencias _repositorioreferencia;

        public ReferenciasController(IRepositorioReferencias repositorioreferencia)
        {
            _repositorioreferencia = repositorioreferencia;

        }

        [HttpGet("RH/Referencia/Index")]
        public async Task<IActionResult> Referencia(int? page, int id_referencia)
        {
            var referencia = await _repositorioreferencia.ObtenerListado(id_referencia);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedreferencia = referencia
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(referencia.Count() / (double)pageSize);

            return View(pagedreferencia);
        }

        [HttpGet("RH/Cursos/Detalles/{id_referencia}")]
        public async Task<IActionResult> Details(int id_referencia)
        {
            // Obtener el curso según el ID
            var re = await _repositorioreferencia.ObtenerListado(id_referencia);

            if (re == null)
            {
                return NotFound();
            }

            return View(re);
        }

        // GET: CursosController/Create
        [HttpGet("RH/Referencias/Create")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: CursosController/Create
        [HttpPost("RH/Referencias/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Referencia re)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioreferencia.CrearAsync(re);
                    return RedirectToAction(nameof(Index));
                }
                return View(re);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la referencia: {ex.Message}");
                return View(re);
            }
        }






        [HttpGet("RH/Cursos/Eliminar/{id_referencia}")]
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
        [HttpPost("RH/Cursos/Eliminar/{id_referencia}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_referencia, IFormCollection collection)
        {
            try
            {
                await _repositorioreferencia.EliminarAsync(id_referencia);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

    }
}
