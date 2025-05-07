using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using AQUA_CORE.ViewsModels.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Threading.Tasks;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;


namespace AQUA_CORE.Controllers.RH
{
    public class IncidenciasController : Controller
    {
        private readonly IRepositorioIncidencias _repositorioIncidencias;
        private readonly IRepositorioEmpleado _repositorioEmpleado;

        public IncidenciasController(IRepositorioIncidencias repositorioIncidencias, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioIncidencias = repositorioIncidencias;
            _repositorioEmpleado = repositorioEmpleado;
        }

        [HttpGet]
        public async Task<IActionResult> Incidencias(string nombreEmpleado, DateTime? fechaInicio, DateTime? fechaFin, string estado)
        {
            var lista = await _repositorioIncidencias.ObtenerResumen();
            var query = lista.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombreEmpleado))
                query = query.Where(i => i.nombre_completo.Contains(nombreEmpleado, StringComparison.OrdinalIgnoreCase));

            if (fechaInicio.HasValue)
                query = query.Where(i => i.FechaIncidencia >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(i => i.FechaIncidencia <= fechaFin.Value);

            var estados = query
    .Select(i => i.Estado)
    .Where(e => !string.IsNullOrWhiteSpace(e))
    .Distinct()
    .OrderBy(e => e)
    .ToList();

            ViewBag.Estados = estados;

            var viewModel = new IncidenciasViewModel
            {
                NombreEmpleado = nombreEmpleado,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = estado,
                Resultados = query.ToList()
            };

            return View(viewModel);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Obtener lista de empleados
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            ViewBag.Empleados = empleados.Select(e => new SelectListItem
            {
                Value = e.id_empleado.ToString(),
                Text = e.nombre_completo
            });
            var model = new Incidencias
            {
                FechaIncidencia = DateTime.Now.Date
                
            };

            return View(model);
           
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Incidencias incidencia, IFormFile documento)
        {
            // Obtener lista de empleados
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            ViewBag.Empleados = empleados.Select(e => new SelectListItem
            {
                Value = e.id_empleado.ToString(),
                Text = e.nombre_completo
            });
            if (documento != null && documento.Length > 0)
            {
                string nombreArchivo = Path.GetFileName(documento.FileName);
                string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "IncidenciasAdd");

                if (!Directory.Exists(carpetaDestino))
                    Directory.CreateDirectory(carpetaDestino);

                string rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);
                using (var stream = new FileStream(rutaFisica, FileMode.Create))
                {
                    await documento.CopyToAsync(stream);
                }

                incidencia.documento = nombreArchivo;
                incidencia.ruta = $"/IncidenciasAdd/{nombreArchivo}";
            }


            // Crear la solicitud en la base de datos
            await _repositorioIncidencias.CrearAsync(incidencia);

            // Redirigir al listado, asumiendo que tu acción se llama "Index" o "Vacaciones"
            return RedirectToAction("Incidencias", "Incidencias");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int IdIncidencia)
        {
            var incidencia = await _repositorioIncidencias.ObtenerResumenID(IdIncidencia);
            if (incidencia == null)
            {
                return NotFound();
            }
            return View(incidencia);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int IdIncidencia)
        {
            // Obtener lista de empleados
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            ViewBag.Empleados = empleados.Select(e => new SelectListItem
            {
                Value = e.id_empleado.ToString(),
                Text = e.nombre_completo
            });
            var incidencia = await _repositorioIncidencias.ObtenerDetalleAsync(IdIncidencia);
            if (incidencia == null)
            {
                return NotFound();
            }
            return View(incidencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Incidencias incidencia, IFormFile documento)
        {
            // Obtener lista de empleados
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            ViewBag.Empleados = empleados.Select(e => new SelectListItem
            {
                Value = e.id_empleado.ToString(),
                Text = e.nombre_completo
            });
            try
            {
                var incidenciaExistente = await _repositorioIncidencias.ObtenerDetalleAsync(incidencia.IdIncidencia);
                if (incidenciaExistente == null)
                {
                    return NotFound();
                }
                // Si suben un nuevo documento, lo procesamos
                if (documento != null && documento.Length > 0)
            {
                string nombreArchivo = Path.GetFileName(documento.FileName);
                string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "IncidenciasAdd");

                if (!Directory.Exists(carpetaDestino))
                    Directory.CreateDirectory(carpetaDestino);

                string rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);
                using (var stream = new FileStream(rutaFisica, FileMode.Create))
                {
                    await documento.CopyToAsync(stream);
                }

               incidencia.documento = nombreArchivo;
               incidencia.ruta = $"/IncidenciasAdd/{nombreArchivo}";
            }  
            else
            {
                // Si no subieron archivo, conservar el existente
                incidencia.documento = incidenciaExistente.documento;
                incidencia.ruta = incidenciaExistente.ruta;
            }
                await _repositorioIncidencias.ModificarAsync(incidencia);
                return RedirectToAction("Incidencias", "Incidencias");
            }
            catch (Exception err)
            {
                Console.WriteLine(err.ToString());
                ViewBag.Error = err.ToString();
                return View(incidencia);

            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int IdIncidencia)
        {
            var incidencia = await _repositorioIncidencias.ObtenerDetalleAsync(IdIncidencia);
            if (incidencia == null)
            {
                return NotFound();
            }
            return View(incidencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int IdIncidencia, IFormCollection collection)
        {
            try
            {
                var incidencia = await _repositorioIncidencias.ObtenerDetalleAsync(IdIncidencia);

                if (incidencia == null)
                    return NotFound();

                // Eliminar el archivo físico si existe
                if (!string.IsNullOrEmpty(incidencia.documento))
                {
                    string rutaArchivo = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "IncidenciasAdd", incidencia.documento);

                    if (System.IO.File.Exists(rutaArchivo))
                    {
                        System.IO.File.Delete(rutaArchivo);
                    }
                }

                // Eliminar registro de la base de datos
                await _repositorioIncidencias.Eliminar(IdIncidencia);

                return RedirectToAction(nameof(Incidencias));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar la incidencia: {ex.Message}");
                return View();
            }
        }
    }
}
