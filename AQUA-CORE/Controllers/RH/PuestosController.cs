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
        public async Task<IActionResult> Puestos()
        {
            var puesto = await _repositoriopuestos.ObtenerListado();
            return View(puesto);

        }

        [HttpGet("~/Puestos/Create")]
        public ActionResult Create()
        {
           
            return View();
        }


        [HttpPost("~/Puestos/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Puestos puestos)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    await _repositoriopuestos.CrearAsync(puestos);
                    return RedirectToAction(nameof(Puestos));
                }
                return View(puestos);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el Puesto: {ex.Message}");
                return View(puestos);
            }


        }


        [HttpGet("~/Puestos/Details")]
        public async Task<IActionResult>Details(int id)
        {
            // Obtener el curso según el ID
            var puesto = await _repositoriopuestos.ObtenerDetalleAsync(id);

            if (puesto == null)
            {
                return NotFound();
            }

            return View(puesto);
        }

        [HttpGet("~/Puestos/Delete")]
        public async Task<IActionResult>Delete(int id)
        {
            var puesto = await _repositoriopuestos.ObtenerDetalleAsync(id);
            if (puesto == null)
            {
                return NotFound();
            }
            return View(puesto);
        }

        // POST: CursosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositoriopuestos.Eliminar(id);
                return RedirectToAction(nameof(Puestos));
            }
            catch
            {
                return View();
            }
        }



        [HttpGet]
        public async Task<IActionResult>Editar(int id)
        {
            var puesto = await _repositoriopuestos.ObtenerDetalleAsync(id);
            if (puesto == null)
            {
                return NotFound();
            }
            return View(puesto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Editar(int id,Puestos puestos)
        {

            try
            {
                if (id != puestos.id_puesto)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositoriopuestos.ModificarAsync(puestos);
                    return RedirectToAction(nameof(Puestos));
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



