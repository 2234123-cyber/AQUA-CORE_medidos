using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.Servicio.Lecturas;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
 
    public class Facturacion : Controller
    {

        private readonly IRepositorioLecturas _repositoriolecturas;

        public Facturacion(IRepositorioLecturas repositoriolecturas)
        {
            _repositoriolecturas = repositoriolecturas;
        }


       
        // GET: Facturacion
        public async Task<ActionResult> Index()
        {
            var lecturas = await _repositoriolecturas.ObtenerListado(); 
            return View(lecturas);
        }

        // GET: Facturacion/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var lectura = await _repositoriolecturas.ObtenerDetalleAsync(id);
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
                    await _repositoriolecturas.CrearAsync(objLectura);
                    return RedirectToAction(nameof(Index));
                }
                return View(objLectura);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al guardar los datos. " + ex.Message);
                return View(objLectura);
            }
        }

        // GET: Facturacion/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var lectura = _repositoriolecturas.ObtenerDetalleAsync(id); // Asegúrate de tener este método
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
                    await _repositoriolecturas.ModificarAsync( objLectura); // Asegúrate de tener este método en el repositorio
                    return RedirectToAction(nameof(Index));
                }
                return View(objLectura);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al actualizar los datos. " + ex.Message);
                return View(objLectura);
            }
        }

        // GET: Facturacion/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var lectura = _repositoriolecturas.ObtenerDetalleAsync(id); // Asegúrate de tener este método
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
                await _repositoriolecturas.EliminarAsync(id); // Asegúrate de tener este método en el repositorio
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
