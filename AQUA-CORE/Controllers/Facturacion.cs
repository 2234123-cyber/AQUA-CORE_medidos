using AQUA_CORE.Models.caja;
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


        [HttpGet("Facturacion/Index")]

        // GET: Facturacion
        public ActionResult Index()
        {
            return View();
        }

        // GET: Facturacion/Details/5
        public ActionResult Details(int id)
        {
            var lectura = _repositoriolecturas.ObtenerDetalleAsync(id); // Asegúrate de tener este método en tu repositorio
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
                // Log error aquí si es necesario
                ModelState.AddModelError("", "Ocurrió un error al actualizar los datos. " + ex.Message);
                return View(objLectura);
            }
        }

        // GET: Facturacion/Delete/5
        public ActionResult Delete(int id)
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

        public async Task<IActionResult> ModificarLectura(int id)
        {
           
            var resultado = await _repositoriolecturas.ObtenerDetalleAsync(id);

            if (resultado == null)
            {
                return NotFound();
            }

           
            return View(resultado);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModificarLectura(int id, lecturas lectura)
        {
            try
            {
               
                if (id != lectura.Id)
                {
                    return NotFound();
                }

                // Validar el modelo de la vista
                if (ModelState.IsValid)
                {
                 
                    bool actualizado = await _repositoriolecturas.ActualizarLecturaAsync(lectura);

                    if (actualizado)
                    {
                        // Si la actualización fue exitosa, redirigir a la lista de lecturas
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        // Si no se pudo actualizar, mostrar un error en el modelo
                        ModelState.AddModelError("", "No se pudo actualizar la lectura. Intente de nuevo.");
                        return View(lectura);
                    }
                }

              
                return View(lectura);
            }
            catch (Exception ex)
            {
             
                ModelState.AddModelError("", $"Error al editar la lectura: {ex.Message}");
                return View(lectura);
            }
        }

     
       
    }
}




