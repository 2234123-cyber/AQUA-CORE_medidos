using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Controllers.RH
{
    public class PuestosController : Controller
    {
        private readonly IRepositorioPuestos _repositoriopuestos;
        private readonly IRepositorioEmpleado _repositorioEmpleado;

        public PuestosController(IRepositorioPuestos repositoriopuestos, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioEmpleado = repositorioEmpleado;
            _repositoriopuestos = repositoriopuestos;
        }

        // GET: CursosController
        [HttpGet("RH/Puestos/Puestos")]
        public async Task<IActionResult> Puestos(int? page, int id)
        {
            var puesto = await _repositoriopuestos.ObtenerListado(id);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedpuesto = puesto
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(puesto.Count() / (double)pageSize);

            return View(pagedpuesto);
        }

        [HttpGet("~/Puestos/Create")]
        public ActionResult Create(int id_empleado)
        {
            Puestos puesto = new Puestos();
            puesto.id_empleado = id_empleado;
           
            return View(puesto);
        }


        [HttpPost("~/Puestos/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Puestos puestos)
        {
            try
            {
                    await _repositoriopuestos.CrearAsync(puestos);
                    return RedirectToAction("Puestos", new { id = puestos.id_empleado });
               
            }

            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
                return View(puestos);
            }


        }


        [HttpGet("~/Puestos/Details/{id_puesto}")]
        public async Task<IActionResult>Details(int id_puesto)
        {
            // Obtener el curso según el ID
            var curso = await _repositoriopuestos.ObtenerDetalleAsync(id_puesto);

            if (curso == null)
            {
                return NotFound();
            }

            return View(curso);
        }

        [HttpGet("~/Puestos/Delete/{id_puesto}")]
        public async Task<IActionResult>Delete(int id_puesto)
        {
            var puesto = await _repositoriopuestos.ObtenerDetalleAsync(id_puesto);
            if (puesto == null)
            {
                return NotFound();
            }
            return View(puesto);
        }

        // POST: CursosController/Delete/5
        [HttpPost("~/Puestos/Delete/{id_puesto}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Delete(int id_puesto, IFormCollection collection)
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



        [HttpGet("~/Puestos/Editar/{id_puesto}")]
        public async Task<IActionResult>Editar(int id_puesto)
        {
            var puesto = await _repositoriopuestos.ObtenerDetalleAsync(id_puesto);
            if (puesto == null)
            {
                return NotFound();
            }
            return View(puesto);
        }

        [HttpPost("~/Estudios/Editar/{id_puesto}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Editar(int id_puesto,Puestos puestos)
        {

            try
            {
                if (id_puesto != puestos.id_puesto)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositoriopuestos.ModificarAsync(puestos);
                    return RedirectToAction(nameof(Index));
                }
                return View(puestos);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el descuento: {ex.Message}");
                return View(puestos);
            }
        }

    }
}



