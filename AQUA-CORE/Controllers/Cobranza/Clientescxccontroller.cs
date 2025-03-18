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
using iText.Kernel.Geom;

namespace AQUA_CORE.Controllers
{
    public class ClientesCxcController : Controller
    {
        private readonly IRepositorioClientesCxc _repositoriocxc;
        private readonly IRepositorioCliente _repositorioclientes;
        private readonly IRepositorioConceptos _repositorioconceptos;
        private readonly ILogger<ClientesCxcController> _logger;
        private const int PageSize = 10;
        public ClientesCxcController(IRepositorioClientesCxc repoclientes, IRepositorioConceptos conceptos, ILogger<ClientesCxcController> logger, IRepositorioCliente clientes)
        {
            _repositoriocxc = repoclientes;
            _repositorioconceptos = conceptos;
            _logger = logger;
            _repositorioclientes = clientes;
        }

        // GET: ClientesCxc

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 20; 
            var clientes = await _repositoriocxc.ObtenerVClientesCxcAsync();

            // Paginación
            var totalItems = clientes.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var currentPageItems = clientes.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(currentPageItems);
        }

        // GET: ClientesCxc/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                var conceptos = (await _repositorioconceptos.ObtenerListado()).ToList();
                var clientes = await _repositorioclientes.ObtenerListado();

                ViewBag.Conceptos = conceptos.Select(e => new SelectListItem
                {
                    Value = e.Id_Concepto.ToString(),
                    Text = e.Descripcion
                }).ToList();

                ViewBag.Clientes = clientes.Select(c => new SelectListItem
                {
                    Value = c.IDCliente.ToString(),
                    Text = c.Empresa
                }).ToList();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los datos de creación.");
                ViewBag.ErrorMessage = "Error al cargar los datos.";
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
                modeloclientecxc.subtotalresta = modeloclientecxc.Subtotal;
                modeloclientecxc.ivaresta = modeloclientecxc.IVA;
                modeloclientecxc.totalresta = modeloclientecxc.Total;

                if (!ModelState.IsValid)
                {
                    var conceptos = (await _repositorioconceptos.ObtenerListado()).ToList();
                    var clientes = (await _repositorioclientes.ObtenerListado()).ToList();

                    ViewBag.Conceptos = conceptos.Select(e => new SelectListItem
                    {
                        Value = e.Id_Concepto.ToString(),
                        Text = e.Descripcion
                    }).ToList();

                    ViewBag.Clientes = clientes.Select(c => new SelectListItem
                    {
                        Value = c.IDCliente.ToString(),
                        Text = c.Empresa
                    }).ToList();

                    return View(modeloclientecxc);
                }

                await _repositoriocxc.CrearAsync(modeloclientecxc);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al insertar datos.");
                ModelState.AddModelError("", "Ocurrió un error al insertar los datos.");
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
