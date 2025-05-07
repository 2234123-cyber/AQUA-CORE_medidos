using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.RH
{
    public class EvaluacionesController : Controller
    {
        private readonly IRepositorioEvaluaciones _repositorioEvaluaciones;
        private readonly IRepositorioEmpleado _repositorioEmpleado;
        private readonly IRepositorioEvaluador _repositorioEvaluador;

        public EvaluacionesController(IRepositorioEvaluaciones repositorioEvaluaciones, IRepositorioEmpleado repositorioEmpleado, IRepositorioEvaluador repositorioEvaluador)
        {
            _repositorioEvaluaciones = repositorioEvaluaciones;
            _repositorioEmpleado = repositorioEmpleado;
            _repositorioEvaluador = repositorioEvaluador;

        }

        [HttpGet]
        public async Task<IActionResult> Index(int? id_empleado, int? id_evaluador, DateTime? desde, DateTime? hasta)
        {
            var resumenes = await _repositorioEvaluaciones.ObtenerResumen();

            // Filtros en memoria
            if (id_empleado.HasValue)
                resumenes = resumenes.Where(x => x.id_empleado == id_empleado.Value);

            if (id_evaluador.HasValue)
                resumenes = resumenes.Where(x => x.id_evaluador == id_evaluador.Value);

            if (desde.HasValue)
                resumenes = resumenes.Where(x => x.fecha_evaluacion >= desde.Value);

            if (hasta.HasValue)
                resumenes = resumenes.Where(x => x.fecha_evaluacion <= hasta.Value);

            // Combos únicos a partir de los datos
            ViewBag.Empleados = resumenes.Select(x => new { x.id_empleado, x.empleado }).Distinct()
                                         .OrderBy(x => x.empleado)
                                         .Select(x => new SelectListItem { Value = x.id_empleado.ToString(), Text = x.empleado });

            ViewBag.Evaluadores = resumenes.Select(x => new { x.id_evaluador, x.evaluador }).Distinct()
                                           .OrderBy(x => x.evaluador)
                                           .Select(x => new SelectListItem { Value = x.id_evaluador.ToString(), Text = x.evaluador });

            return View(resumenes);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            var evaluadores = await _repositorioEvaluador.ObtenerListadoAsync(); // debe devolver ID + Nombre

            ViewBag.Empleados = empleados.Select(e => new SelectListItem
            {
                Value = e.id_empleado.ToString(),
                Text = e.nombre_completo
            });

            ViewBag.Evaluadores = evaluadores.Select(ev => new SelectListItem
            {
                Value = ev.id_evaluador.ToString(),
                Text = ev.nombre
            });

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evaluaciones evaluacion, IFormFile archivo)
        {
            await CargarCombosAsync(); // método auxiliar

            if (archivo != null && archivo.Length > 0)
            {
                string nombreArchivo = Path.GetFileName(archivo.FileName);
                string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EvaluacionesAdd");

                if (!Directory.Exists(carpetaDestino))
                    Directory.CreateDirectory(carpetaDestino);

                string rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);
                using (var stream = new FileStream(rutaFisica, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                evaluacion.documento = nombreArchivo;
                evaluacion.ruta = $"/EvaluacionesAdd/{nombreArchivo}";
            }

            await _repositorioEvaluaciones.CrearAsync(evaluacion);
            return RedirectToAction("Index");
        }

        private async Task CargarCombosAsync()
        {
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            var evaluadores = await _repositorioEvaluador.ObtenerTodosAsync();

            ViewBag.Empleados = empleados.Select(e => new SelectListItem
            {
                Value = e.id_empleado.ToString(),
                Text = e.nombre_completo
            });

            ViewBag.Evaluadores = evaluadores.Select(ev => new SelectListItem
            {
                Value = ev.id_evaluador.ToString(),
                Text = ev.nombre
            });
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id_evaluacion)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id_evaluacion);
            if (evaluacion == null)
                return NotFound();

            await CargarCombosAsync();
            return View(evaluacion);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Evaluaciones evaluacion, IFormFile documento)
        {
            
                await CargarCombosAsync();    
            try 
            {
                var evaluacionExistente = await _repositorioEvaluaciones.ObtenerDetalleAsync(evaluacion.id_evaluacion);
                if (evaluacionExistente == null)
                {
                    return NotFound();
                }
                // Si suben un nuevo documento, lo procesamos
                if (documento != null && documento.Length > 0)
                {
                    string nombreArchivo = Path.GetFileName(documento.FileName);
                    string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EvaluacionesAdd");

                    if (!Directory.Exists(carpetaDestino))
                        Directory.CreateDirectory(carpetaDestino);

                    string rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);
                    using (var stream = new FileStream(rutaFisica, FileMode.Create))
                    {
                        await documento.CopyToAsync(stream);
                    }

                    evaluacion.documento = nombreArchivo;
                    evaluacion.ruta = $"/EvaluacionesAdd/{nombreArchivo}";
                }
                else
                {
                    // Si no subieron archivo, conservar el existente
                    evaluacion.documento = evaluacionExistente.documento;
                    evaluacion.ruta = evaluacionExistente.ruta;
                }

                await _repositorioEvaluaciones.ModificarAsync(evaluacion);
            return RedirectToAction("Index");
            }
            catch(Exception err)
            {
                Console.WriteLine(err.ToString());
                ViewBag.Error = err.ToString();
                return View(evaluacion);

            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id_evaluacion)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id_evaluacion);
            if (evaluacion == null)
                return NotFound();

            return View(evaluacion);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id_Evaluacion)
        {
            var evaluacion = await _repositorioEvaluaciones.ObtenerDetalleAsync(id_Evaluacion);
            if (evaluacion == null)
                return NotFound();

            return View(evaluacion);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id_Evaluacion)
        {
            await _repositorioEvaluaciones.Eliminar(id_Evaluacion);
            return RedirectToAction(nameof(Index));
        }
    }
}