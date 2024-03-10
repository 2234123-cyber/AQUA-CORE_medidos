using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class SectoresController : Controller
    {
        private readonly IRepositorioSectores _repositorioSectores;

        public SectoresController(IRepositorioSectores repositorioSectores)
        {
            _repositorioSectores = repositorioSectores;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var listadoSectores = await _repositorioSectores.ObtenerListado();
                return View(listadoSectores);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cargar la lista de sectores: {ex.Message}";
                return View("Error");
            }
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Sectores sector)
        {
            if (ModelState.IsValid)
            {
                await _repositorioSectores.CrearAsync(sector);
                return RedirectToAction(nameof(Index));
            }
            return View(sector);
        }

        public async Task<IActionResult> Detalles(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
                if (sector == null)
                {
                    return NotFound();
                }
                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al obtener detalles del sector: {ex.Message}";
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
                if (sector == null)
                {
                    return NotFound();
                }
                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cargar la información para edición: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Sectores sector)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _repositorioSectores.ActualizarAsync(sector);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Error al actualizar el sector: {ex.Message}";
                    return View("Error");
                }
            }
            return View(sector);
        }


        public async Task<IActionResult> Eliminar(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
                if (sector == null)
                {
                    return NotFound();
                }
                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ConfirmarEliminacion(string claveSec)
        {
            try
            {
                var sector = await _repositorioSectores.ObtenerPorClaveAsync(claveSec);
                if (sector == null)
                {
                    return NotFound();
                }
                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("EliminarConfirmado")]
        public async Task<IActionResult> EliminarConfirmado(string claveSec)
        {
            try
            {
                await _repositorioSectores.EliminarAsync(claveSec);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }

    }
}