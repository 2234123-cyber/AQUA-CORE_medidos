using AQUA_CORE.Models;
using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.Servicio.Lecturas;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class Facturacion : Controller
    {
        private readonly IRepositorioLecturas _repositorioLecturas;

        // Constructor: Inyectar el repositorio
        public Facturacion(IRepositorioLecturas repositorioLecturas)
        {
            _repositorioLecturas = repositorioLecturas;
        }

        // GET: Facturacion
        public ActionResult Index()
        {
            return View();
        }

        // GET: Facturacion/Details/5
        public ActionResult Details(int id)
        {
            var lectura = _repositorioLecturas.ObtenerDetalleAsync(id); // Asegúrate de tener este método en tu repositorio
            if (lectura == null)
            {
                return NotFound();
            }
            return View(lectura);
        }

        // GET: Facturacion/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Facturacion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(lecturas objLectura)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioLecturas.CrearAsync(objLectura);
                    return RedirectToAction(nameof(Index));
                }
                return View(objLectura); // Retorna la vista con los errores de validación
            }
            catch (Exception ex)
            {
                // Log error aquí si es necesario
                ModelState.AddModelError("", "Ocurrió un error al guardar los datos. " + ex.Message);
                return View(objLectura);
            }
        }

        // GET: Facturacion/Edit/5
        public ActionResult Edit(int id)
        {
            var lectura = _repositorioLecturas.ObtenerDetalleAsync(id); // Asegúrate de tener este método
            if (lectura == null)
            {
                return NotFound();
            }
            return View(lectura);
        }

        // POST: Facturacion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, lecturas objLectura)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioLecturas.ModificarAsync( objLectura); // Asegúrate de tener este método en el repositorio
                    return RedirectToAction(nameof(Index));
                }
                return View(objLectura);
            }
            catch (Exception ex)
            {
                // Log error aquí si es necesario
                ModelState.AddModelError("", "Ocurrió un error al actualizar los datos. " + ex.Message);
                return View(objLectura);
            }
        }

        // GET: Facturacion/Delete/5
        public ActionResult Delete(int id)
        {
            var lectura = _repositorioLecturas.ObtenerDetalleAsync(id); // Asegúrate de tener este método
            if (lectura == null)
            {
                return NotFound();
            }
            return View(lectura);
        }

        // POST: Facturacion/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioLecturas.EliminarAsync(id); // Asegúrate de tener este método en el repositorio
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log error aquí si es necesario
                ModelState.AddModelError("", "Ocurrió un error al eliminar los datos. " + ex.Message);
                return View();
            }
        }
    }
}
