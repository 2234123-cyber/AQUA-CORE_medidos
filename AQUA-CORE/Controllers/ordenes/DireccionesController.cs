using AQUA_CORE.Models;
using AQUA_CORE.Models.ordenes;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.ordenes
{
    public class DireccionesController : Controller
    {
            private readonly IRepositorioc_direccion _repositorioc_direccion;
           private readonly IRespositorioDatosEmpresa _datosEmpresaService;
            private readonly IPdfServicioCatalogo _pdfService;

            public DireccionesController(IRepositorioc_direccion repositorioc_direccion, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
            {
            _repositorioc_direccion = repositorioc_direccion;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }


        [HttpGet("Direcciones/Index")]
        public async Task<IActionResult> Index(int? page)
            {
                var direcciones = await _repositorioc_direccion.ObtenerListado();

                int pageSize = 10; // Número de elementos por página
                int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

                var pageddirecciones = direcciones
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = pageNumber;
                ViewBag.TotalPages = (int)Math.Ceiling(direcciones.Count() / (double)pageSize);

                return View(pageddirecciones);
            }

            // GET: Almacenes/Create
            public IActionResult Create()
            {
                return View();
            }

            // POST: Almacenes/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(c_direccion modeloDireccion)
            {
                if (!ModelState.IsValid)
                {
                    return View(modeloDireccion);
                }

            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioc_direccion.CrearAsync(modeloDireccion);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                ViewBag.DIRECCION = await _repositorioc_direccion.ObtenerListado();
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloDireccion);
            }
            return RedirectToAction("Index");
        }

            // GET:direcciones/Edit/5
            public async Task<IActionResult> Edit(int id)
            {
                if (id == 0)
                {
                    return NotFound();
                }

                var direccion = await _repositorioc_direccion.ObtenerDetalleAsync(id);
                if (direccion == null)
                {
                    return NotFound();
                }

                return View(direccion);
            }

            // POST: Almacenes/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, c_direccion modeloDireccion)
            {
                if (id != modeloDireccion.ID)
                {
                    return NotFound();
                }

                if (!ModelState.IsValid)
                {
                    return View(modeloDireccion);
                }

                try
                {
                    await _repositorioc_direccion.ModificarAsync(modeloDireccion);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Error al editar la Direccion {ex.Message}";
                    return View(modeloDireccion);
                }
            }

            // GET: Almacenes/Details/5
            public async Task<IActionResult> Details(int id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var DIRECCION = await _repositorioc_direccion.ObtenerDetalleAsync(id);
                if (DIRECCION == null)
                {
                    return NotFound();
                }

                return View(DIRECCION);
            }

            // GET: Almacenes/Delete/5
            public async Task<IActionResult> Delete(int id)
            {
                if (id == 0)
                {
                    return NotFound();
                }

                try
                {
                    var DIRECCION = await _repositorioc_direccion.ObtenerDetalleAsync(id);
                    if (DIRECCION == null)
                    {
                        return NotFound();
                    }

                await _repositorioc_direccion.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Error al intentar cargar la direccion para eliminación: {ex.Message}";
                    return View("Error");
                }
            }

            // POST: Almacenes/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> ConfirmarEliminacion(int id)
            {
                if (id == 0)
                {
                    return NotFound();
                }

                try
                {
                    var DIRECCION = await _repositorioc_direccion.ObtenerDetalleAsync(id);
                    if (DIRECCION == null)
                    {
                        return NotFound();
                    }

                    await _repositorioc_direccion.EliminarAsync(id);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Error al eliminar la Direccion: {ex.Message}";
                    return View("Error");
                }
            }

            // Método para generar reporte PDF
            public async Task<IActionResult> GenerarReportePDFDirecciones()
            {
            // Obtener el listado desde el repositorio de forma asíncrona

            IEnumerable<c_direccion> enumerableDirecciones = await _repositorioc_direccion.ObtenerListado();
            List<c_direccion> listado = enumerableDirecciones.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listado.ToList());

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return NotFound("No se pudo generar el reporte PDF.");
                }

                return File(pdfBytes, "application/pdf", "ReporteDirecciones.pdf");
            }

            // Método para imprimir catálogo en Excel
            public async Task<IActionResult> ImprimirCatalogoExcel()
            {
                try
                {
                    var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                    var direccionesvista = await _repositorioc_direccion.ObtenerListado();
                    var stream = await _repositorioc_direccion.GenerarCatalogoExcelAsync(direccionesvista, datosEmpresa.NombreEmpresa);

                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_direcciones.xlsx");
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Error al descargar el catálogo de Direcciones en Excel: {ex.Message}";
                    return View("Error");
                }
            }
        }
    }
