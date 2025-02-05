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
        public async Task<ActionResult> Index()
        {
            var lecturas = await _repositorioLecturas.ObtenerListado(); 
            return View(lecturas);
        }

        // GET: Facturacion/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var lectura = await _repositorioLecturas.ObtenerDetalleAsync(id);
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
            var lectura = await _repositorioLecturas.ObtenerDetalleAsync(id);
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
                    await _repositorioLecturas.ModificarAsync(objLectura);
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
            var lectura = await _repositorioLecturas.ObtenerDetalleAsync(id);
            if (lectura == null)
            {
                return NotFound();
            }
            return View(lectura);
        }

        // POST: Facturacion/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    try
        //    {
        //        await _repositorioLecturas.EliminarAsync(id);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", "Ocurrió un error al eliminar los datos. " + ex.Message);
        //        return View();
        //    }
        //}
    }
}
