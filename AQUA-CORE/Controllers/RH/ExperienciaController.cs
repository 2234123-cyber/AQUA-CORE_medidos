using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{

    [Route("Experiencia")]
    public class ExperienciaController : Controller
    {
        private readonly IRepositorioExperiencia _repositorioExperiencia;
        private readonly IRepositorioEmpleado _repositorioEmpleado;

        public ExperienciaController(IRepositorioExperiencia repositorioExperiencia, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioExperiencia = repositorioExperiencia;
            _repositorioEmpleado = repositorioEmpleado;
        }

        // GET: ExperienciaController
        [HttpGet("Experiencia")]
        public async Task<IActionResult> Experiencia(int? page, int id)
        {
            var experiencias = await _repositorioExperiencia.ObtenerListado(id);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedExperiencias = experiencias
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(experiencias.Count() / (double)pageSize);

            return View(pagedExperiencias);
        }

        // GET: ExperienciaController/Details/5
        [HttpGet("Details/{id_experiencia}")]
        public async Task<IActionResult>Details(int id_experiencia)
        {
            var experiencia = await _repositorioExperiencia.ObtenerDetalleAsync(id_experiencia);
            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(experiencia.id_empleado);
            ViewBag.empleado = empleado?.nombre_completo ?? "Empleado no encontrado";
            ViewBag.Numempleado = empleado?.num_empleado ?? "Empleado no encontrado";

            if (experiencia == null)
            {
                return NotFound();
            }

            return View(experiencia);
        }

        // GET: ExperienciaController/Create
        [HttpGet("Create")]
        public async Task<IActionResult> Create(int id_empleado)
        {
            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(id_empleado);
            ViewBag.id_empleado = id_empleado;
            ViewBag.numempleado = empleado.num_empleado;
            ViewBag.nombre_empleado = empleado.nombre_completo;
            if (empleado == null)
            {
                return NotFound();
            }
            Experiencia experiencia = new Experiencia
            {
                id_empleado = id_empleado,
            };

            return View(experiencia);
        }

        // POST: ExperienciaController/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Experiencia experiencia, IFormFile documento)
        {
            try
            {
                if (documento != null && documento.Length > 0)
                {
                    string carpeta = "ExperienciaAdd";
                    string nombreArchivo = Path.GetFileName(documento.FileName);
                    string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", carpeta);

                    if (!Directory.Exists(rutaCarpeta))
                    {
                        Directory.CreateDirectory(rutaCarpeta);
                    }

                    string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);
                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await documento.CopyToAsync(stream);
                    }

                    experiencia.documento = nombreArchivo;
                    experiencia.ruta = $"/{carpeta}/{nombreArchivo}"; // ruta relativa para poder acceder desde navegador
                }

                await _repositorioExperiencia.CrearAsync(experiencia);
                return RedirectToAction("Experiencias", new { id = experiencia.id_empleado });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(experiencia.id_empleado);
                ViewBag.id_empleado = experiencia.id_empleado;
                ViewBag.nombre_empleado = empleado?.nombre_completo;
                return View(experiencia);
            }
        }

        [HttpGet("Descargar/{id}")]
        public async Task<IActionResult> Descargar(int id)
        {
            var experiencia = await _repositorioExperiencia.ObtenerPorIdAsync(id); // Ajusta esto según tu repositorio

            if (experiencia == null || string.IsNullOrEmpty(experiencia.ruta))
            {
                return NotFound("Archivo no encontrado");
            }

            var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ExperienciaAdd", experiencia.documento);

            if (!System.IO.File.Exists(rutaFisica))
            {
                return NotFound("El archivo no existe físicamente.");
            }

            var tipoContenido = "application/pdf"; // Puedes hacerlo dinámico si lo necesitas
            var nombreDescarga = experiencia.documento;

            var bytes = await System.IO.File.ReadAllBytesAsync(rutaFisica);
            return File(bytes, tipoContenido, nombreDescarga);
        }

        [HttpGet("SubirArchivos/{id}")]
        public async Task<IActionResult> SubirArchivos(int id)
        {
            var experiencia = await _repositorioExperiencia.ObtenerPorIdAsync(id);

            if (experiencia == null)
                return NotFound();

            ViewBag.TituloCurso = experiencia.puesto;
            return View(experiencia); // Puedes usar un modelo simple si solo necesitas el ID
        }
        [HttpPost("SubirArchivos/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirArchivos(int id, IFormFile archivo)
        {
            var experiencia = await _repositorioExperiencia.ObtenerPorIdAsync(id);

            if (experiencia == null)
                return NotFound();

            if (archivo != null && archivo.Length > 0)
            {
                string carpeta = "ExperienciaAdd";
                string nombreArchivo = $"Experiencia{id}_{Path.GetFileName(archivo.FileName)}";
                string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", carpeta);

                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }

                string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                experiencia.documento = nombreArchivo;
                experiencia.ruta = $"/{carpeta}/{nombreArchivo}";

                await _repositorioExperiencia.ModificarAsync(experiencia);
            }

            return RedirectToAction("Detalles", "RH", new { id = experiencia.id_empleado, tab = "estudios" });
        }

        [HttpPost("EliminarArchivoConfirmado")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarArchivoConfirmado(int id)
        {
            var experiencia = await _repositorioExperiencia.ObtenerPorIdAsync(id);
            if (experiencia == null)
                return NotFound();

            if (!string.IsNullOrEmpty(experiencia.documento))
            {
                string nombreArchivo = Path.GetFileName(experiencia.documento); // asegurarse de que no venga con ruta

                var rutaArchivo = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EstudiosAdd", nombreArchivo);

                if (System.IO.File.Exists(rutaArchivo))
                {
                    System.IO.File.Delete(rutaArchivo);
                }

                experiencia.documento = null;
                experiencia.ruta = null;

                await _repositorioExperiencia.ModificarAsync(experiencia);
            }

            return RedirectToAction("Detalles", "RH", new { id = experiencia.id_empleado, tab = "experiencia" });
        }


        // GET: ExperienciaController/Delete/5
        [HttpGet("Delete/{id_experiencia}")]
        public async Task<IActionResult> Delete(int id_experiencia)
        {
            var experiencia = await _repositorioExperiencia.ObtenerDetalleAsync(id_experiencia);
            if (experiencia == null)
            {
                return NotFound();
            }
            return View(experiencia);
        }

        // POST: ExperienciaController/Delete/5
        [HttpPost("Delete/{id_experiencia}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_experiencia, IFormCollection collection)
        {
            try
            {
                await _repositorioExperiencia.Eliminar(id_experiencia);
                return RedirectToAction(nameof(Experiencia));
            }
            catch
            {
                return View();
            }
        }

        // GET:ExperienciaController/Edit/5
        [HttpGet("Edit/{id_experiencia}")]
        public async Task<IActionResult> Edit(int id_experiencia)
        {
            var experiencia = await _repositorioExperiencia.ObtenerPorIdAsync(id_experiencia);
            if (experiencia == null)
            {
                return NotFound();
            }

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(experiencia.id_empleado);
            ViewBag.empleado = empleado?.nombre_completo ?? "Empleado no encontrado";
            ViewBag.Numempleado = empleado?.num_empleado ?? "Empleado no encontrado";
            if (empleado == null)
            {
                return NotFound();
            }

            var model = new Experiencia
            {
                id_experiencia = experiencia.id_experiencia,
                empresa = experiencia.empresa,
                puesto = experiencia.puesto,
                fecha_inicio = experiencia.fecha_inicio,
                fecha_fin = experiencia.fecha_fin,
                descripcion = experiencia.descripcion,
                contacto_referencia = experiencia.contacto_referencia,
                telefono_referencia = experiencia.telefono_referencia,
                email_referencia = experiencia.email_referencia,
                tipo_contrato = experiencia.tipo_contrato,
                motivo_salida = experiencia.motivo_salida,
                documento = experiencia.documento,
                verificado = experiencia.verificado,
                observaciones_jefe = experiencia.observaciones_jefe,
                id_empleado = experiencia.id_empleado,
            };

            return View(model);
        }

        // POST: ExperienciaController/Edit/5
        [HttpPost("Edit/{id_experiencia}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id_experiencia, Experiencia experiencias)
        {
            try
            {
                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(experiencias.id_empleado);
                ViewBag.empleado = empleado?.nombre_completo ?? "Empleado no encontrado";
                ViewBag.Numempleado = empleado?.num_empleado ?? "Empleado no encontrado";
                await _repositorioExperiencia.ModificarAsync(experiencias);

                return Redirect(Url.Action("Detalles", "RH", new { id = experiencias.id_empleado }) + "#experiencia");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el documento: {ex.Message}");

                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(experiencias.id_empleado);
                ViewBag.empleado = empleado?.nombre_completo ?? "Empleado no encontrado";

                return View(experiencias);
            }
        }

    }
}
