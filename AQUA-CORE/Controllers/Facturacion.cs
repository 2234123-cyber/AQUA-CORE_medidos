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
        public ActionResult Index()
        {
            return View();
        }

        // GET: Facturacion/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Facturacion/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Facturacion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Facturacion/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Facturacion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: Facturacion/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Facturacion/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }


       
           
         



            [HttpPost]
            public async Task<IActionResult> Edit(lecturas lectura)
            {
                if (ModelState.IsValid)
                {
                    // Actualizar la lectura en el repositorio
                    var resultado = await _repositoriolecturas.ActualizarLecturaAsync(lectura);

                    if (resultado)
                    {
                        // Redirigir al índice después de guardar los cambios
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "No se pudo actualizar la lectura.");
                    }
                }

                // Si el modelo no es válido, regresa a la vista de edición
                return View(lectura);
            }
        }
    }



