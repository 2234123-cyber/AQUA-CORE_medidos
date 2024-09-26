using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Cobranza
{
    public class Clientes : Controller
    {
        private readonly IRepositorioCliente _repositorioCliente;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public Clientes(IRepositorioCliente repositorioCliente, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa repositorioEmpresa)
        {
            _repositorioCliente = repositorioCliente;
            _datosEmpresaService = repositorioEmpresa;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(int? page)
        {
            var clientes = await _repositorioCliente.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedClientes = clientes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(clientes.Count() / (double)pageSize);

            return View(pagedClientes);
        }

        // GET: Cobranza/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: Cobranza/Create
        [HttpPost]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            await _repositorioCliente.CrearAsync(cliente);

            return RedirectToAction("Index");
        }

        // GET: Cobranza/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _repositorioCliente.ObtenerDetalleAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Cobranza/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.IDCliente)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            await _repositorioCliente.ModificarAsync(cliente);

            return RedirectToAction("Index");
        }

        // GET: Cobranza/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteDetalle = await _repositorioCliente.ObtenerDetalleAsync(id);

            if (clienteDetalle == null)
            {
                return NotFound();
            }

            return View(clienteDetalle);
        }

        // GET: Cobranza/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var cliente = await _repositorioCliente.ObtenerDetalleAsync(id);
                if (cliente == null)
                {
                    return NotFound();
                }

                return View(cliente);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el cliente para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: Cobranza/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var cliente = await _repositorioCliente.ObtenerDetalleAsync(id);
                if (cliente == null)
                {
                    return NotFound();
                }

                await _repositorioCliente.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el cliente: {ex.Message}";
                return View("Error");
            }
        }

        public async Task<IActionResult> GenerarReportePDFClientes()
        {
            // Obtener el listado de clientes desde el repositorio de forma asíncrona
            IEnumerable<Cliente> listadoClientes = await _repositorioCliente.ObtenerListado();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoClientes.ToList());

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteClientes.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var clientes = await _repositorioCliente.ObtenerListado();
                var stream = await _repositorioCliente.GenerarCatalogoExcelAsync(clientes, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_clientes.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Clientes en Excel: {ex.Message}";
                return View("Error");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioCliente.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioCliente.Activar(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
