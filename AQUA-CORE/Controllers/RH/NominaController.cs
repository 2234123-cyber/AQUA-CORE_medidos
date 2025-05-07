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
            var nomina = await _repositorioNomina.ObtenerListado();
            return View(nomina);
        }


        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( nomina nomina, IFormFile archivo)
        {
            try
            {

                if (archivo != null && archivo.Length > 0)
                {
                    string nombreArchivo = Path.GetFileName(archivo.FileName);
                    string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "NominasAdd");

                    if (!Directory.Exists(carpetaDestino))
                        Directory.CreateDirectory(carpetaDestino);

                    string rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);
                    using (var stream = new FileStream(rutaFisica, FileMode.Create))
                    {
                        await archivo.CopyToAsync(stream);
                    }

                    nomina.documento = nombreArchivo;
                    nomina.ruta = $"/NominasAdd/{nombreArchivo}";
                }
                await _repositorioNomina.CrearAsync(nomina);
                    return RedirectToAction("Nomina", "Nomina");
                
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Nomina: {ex.Message}");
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
        public async Task<IActionResult> Edit(nomina Nomina, IFormFile documento)
        {
            try
            {
                var nominaExistente = await _repositorioNomina.ObtenerDetalleAsync(Nomina.IdNomina);
                if (nominaExistente == null)
                {
                    return NotFound();
                }

                // Si suben un nuevo documento, lo procesamos
                if (documento != null && documento.Length > 0)
                {
                    string nombreArchivo = Path.GetFileName(documento.FileName);
                    string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "NominasAdd");

                    if (!Directory.Exists(carpetaDestino))
                        Directory.CreateDirectory(carpetaDestino);

                    string rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);
                    using (var stream = new FileStream(rutaFisica, FileMode.Create))
                    {
                        await documento.CopyToAsync(stream);
                    }

                    Nomina.documento = nombreArchivo;
                    Nomina.ruta = $"/NominasAdd/{nombreArchivo}";
                }
                else
                {
                    // Si no subieron archivo, conservar el existente
                    Nomina.documento = nominaExistente.documento;
                    Nomina.ruta = nominaExistente.ruta;
                }

                await _repositorioNomina.ModificarAsync(Nomina);
                return RedirectToAction("Nomina", "Nomina");
            }
            catch (Exception err)
            {
                Console.WriteLine(err.ToString());
                ViewBag.Error = err.ToString();
                return View(Nomina);
            }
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
                var incidencia = await _repositorioNomina.ObtenerDetalleAsync(id);
                await _repositorioNomina.Eliminar(id);
                return RedirectToAction("Nomina", "Nomina");
            }
              
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar la Incidencia: {ex.Message}");
                return View();
            }
        }
    }
}