using AQUA_CORE.Models;
using AQUA_CORE.Repositories;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.Linq;
using System;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using AQUA_CORE.Models.Clientes;

namespace AQUA_CORE.Controllers
{
    public class ClientesCxcController : Controller
    {
        private readonly IRepositorioClientesCxc _repositoriocxc;
        private readonly IRepositorioConceptos _repositorioconceptos;
        private readonly ILogger<ClientesCxcController> _logger;

        public ClientesCxcController(IRepositorioClientesCxc repoclientes, IRepositorioConceptos conceptos, ILogger<ClientesCxcController> logger)
        {
            _repositoriocxc = repoclientes;
            _repositorioconceptos = conceptos;
            _logger = logger;
        }

        // GET: ClientesCxc
        public async Task<IActionResult> Index()
        {
            var clientes = await _repositoriocxc.ObtenerListadoAsync();
            return View(clientes);
        }

        // GET: ClientesCxc/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                var concept = (await _repositorioconceptos.ObtenerListado()).ToList();

                if (concept == null || !concept.Any())
                {
                    ViewBag.ErrorMessage = "No hay conceptos disponibles. Verifique los datos.";
                    _logger.LogWarning("No hay conceptos en la base de datos.");
                }

                ViewBag.Conceptos = concept?.Any() ?? false
                    ? concept.Select(e => new SelectListItem
                    {
                        Value = e.Id_Concepto.ToString(),
                        Text = e.Descripcion
                    }).ToList()
                    : new List<SelectListItem>();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los Conceptos.");
                ViewBag.ErrorMessage = $"Error al cargar los Conceptos: {ex.Message}";
                return View("Error");
            }
        }

        // POST: Crear nuevo cargo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientesCxc modeloclientecxc)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Errores en el modelo: " + string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));

                    var concept = (await _repositorioconceptos.ObtenerListado()).ToList();
                    ViewBag.Conceptos = concept?.Any() ?? false
                        ? concept.Select(e => new SelectListItem
                        {
                            Value = e.Id_Concepto.ToString(),
                            Text = e.Descripcion
                        }).ToList()
                        : new List<SelectListItem>();

                    return View(modeloclientecxc);
                }

                await _repositoriocxc.CrearAsync(modeloclientecxc);
                _logger.LogInformation("Datos insertados correctamente");

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al insertar datos en Crear");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Error: {ex.Message}");

                var concept = (await _repositorioconceptos.ObtenerListado()).ToList();
                ViewBag.Conceptos = concept?.Any() ?? false
                    ? concept.Select(e => new SelectListItem
                    {
                        Value = e.Id_Concepto.ToString(),
                        Text = e.Descripcion
                    }).ToList()
                    : new List<SelectListItem>();

                return View(modeloclientecxc);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int idCliente)
        {
            var cliente = await _repositoriocxc.ObtenerDetalleAsync(idCliente);
            if (cliente == null)
            {
                _logger.LogWarning($"No se encontró el cliente con ID {idCliente}");
                return NotFound();
            }

            var conceptos = await _repositorioconceptos.ObtenerListado();
            ViewBag.Conceptos = conceptos.Select(e => new SelectListItem
            {
                Value = e.Id_Concepto.ToString(),
                Text = e.Descripcion
            }).ToList();

            return View(cliente);
        }

        // POST: Actualizar un cliente
        [HttpPost]
        public async Task<IActionResult> Edit(ClientesCxc cliente)
        {
            if (!ModelState.IsValid)
            {
                var conceptos = await _repositorioconceptos.ObtenerListado();
                ViewBag.Conceptos = conceptos.Select(e => new SelectListItem
                {
                    Value = e.Id_Concepto.ToString(),
                    Text = e.Descripcion
                }).ToList();

                return View(cliente);
            }

            await _repositoriocxc.ModificarAsync(cliente);
            return RedirectToAction(nameof(Index));
        }

        // POST: Eliminar un cliente
        // GET: ClientesCxc/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int idCliente)
        {
            var cliente = await _repositoriocxc.ObtenerDetalleAsync(idCliente);
            if (cliente == null)
            {
                _logger.LogWarning($"No se encontró el cliente con ID {idCliente}");
                return NotFound();
            }

            var conceptos = await _repositorioconceptos.ObtenerListado();
            ViewBag.Conceptos = conceptos.Select(e => new SelectListItem
            {
                Value = e.Id_Concepto.ToString(),
                Text = e.Descripcion
            }).ToList();

            return View(cliente);
        }

        // POST: ClientesCxc/Delete
        // POST: ClientesCxc/Delete
        [HttpPost]
    
        public async Task<IActionResult> DeleteConfirmed(int idCliente)
        {
            try
            {
                var cliente = await _repositoriocxc.ObtenerDetalleAsync(idCliente);
                if (cliente == null)
                {
                    _logger.LogWarning($"No se encontró el cliente con ID {idCliente}");
                    return NotFound();
                }

                await _repositoriocxc.EliminarAsync(idCliente);
                _logger.LogInformation($"Cliente con ID {idCliente} eliminado correctamente");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al eliminar el cliente con ID {idCliente}");
                return BadRequest($"Ocurrió un error al eliminar el cliente. Error: {ex.Message}");
            }
        }


    }
}
