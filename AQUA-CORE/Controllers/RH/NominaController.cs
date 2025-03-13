using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.RH
{
    public class NominaController : Controller
    {
        private readonly IRepositorioNomina _repositorioNomina;

        public NominaController(IRepositorioNomina repositorioNomina)
        {
            _repositorioNomina = repositorioNomina;
        }

        [HttpGet("RH/Nomina/Nomina")]
        public async Task<IActionResult> Nomina()
        {
            var nominas = await _repositorioNomina.ObtenerListado();
            return View(nominas);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(nomina nomina)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioNomina.CrearAsync(nomina);
                    return RedirectToAction(nameof(Nomina));
                }
                return View(nomina);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Nómina: {ex.Message}");
                return View(nomina);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var nomina = await _repositorioNomina.ObtenerDetalleAsync(id);
            if (nomina == null)
            {
                return NotFound();
            }
            return View(nomina);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var nomina = await _repositorioNomina.ObtenerDetalleAsync(id);
            if (nomina == null)
            {
                return NotFound();
            }
            return View(nomina);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioNomina.Eliminar(id);
                return RedirectToAction(nameof(Nomina));
            }
            catch
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var nomina = await _repositorioNomina.ObtenerDetalleAsync(id);
            if (nomina == null)
            {
                return NotFound();
            }
            return View(nomina);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, nomina nomina)
        {
            try
            {
                if (id != nomina.IdNomina)
                {
                    return NotFound();
                }
                if (ModelState.IsValid)
                {
                    await _repositorioNomina.ModificarAsync(nomina);
                    return RedirectToAction(nameof(Nomina));
                }
                return View(nomina);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la Nómina: {ex.Message}");
                return View(nomina);
            }
        }
    }
}