using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.RH
{

    public class EstudiosController : Controller
    {
        private readonly IRepositorioEstudios _repositorioEstudios;
        private readonly IRepositorioEmpleado _repositorioEmpleado;
        public EstudiosController(IRepositorioEstudios repositorioEstudios, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioEmpleado = repositorioEmpleado;
            _repositorioEstudios = repositorioEstudios;
        }



        [HttpGet("Estudios/Create")]
        public async Task<IActionResult> Create(int id_empleado)
        {
            // Obtener el curso según el ID
       
            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(id_empleado);
            if (empleado != null)
            {
                ViewBag.id_empleado = empleado.id_empleado;
            }
            else
            {
                ViewBag.id_empleado = 0; // o cualquier valor por defecto o dejarlo sin asignar
            }
            ViewBag.num_empleado = empleado?.num_empleado ?? "Empleado no encontrado";
            ViewBag.nombre_empleado = empleado?.nombre_completo ?? "Empleado no encontrado";

            Estudios  estudio = new Estudios
            {
                id_empleado = id_empleado
            };


            return View(estudio);
        }

        [HttpPost("Estudios/Create")]
        public async Task<IActionResult> Create(Estudios estudio, IFormFile documento)
        {

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(estudio.id_empleado);
            ViewBag.id_empleado = empleado.id_empleado;
            ViewBag.num_empleado = empleado?.num_empleado ?? "Empleado no encontrado";
            ViewBag.nombre_empleado = empleado?.nombre_completo ?? "Empleado no encontrado";
            try
            {
                if (documento != null && documento.Length > 0)
                {
                    string carpeta = "EstudiosAdd";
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

                    estudio.documento = nombreArchivo;
                    estudio.ruta = $"/{carpeta}/{nombreArchivo}"; // ruta relativa para poder acceder desde navegador
                }

                await _repositorioEstudios.CrearAsync(estudio);
                return Redirect(Url.Action("Detalles", "RH", new { id = estudio.id_empleado }) + "#estudios");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
              
                return View(estudio);
            }
        }

        [HttpGet("Estudios/Descargar/{id}")]
        public async Task<IActionResult> Descargar(int id)
        {
            var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id); // Ajusta esto según tu repositorio

            if (estudio == null || string.IsNullOrEmpty(estudio.ruta))
            {
                return NotFound("Archivo no encontrado");
            }

            var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EstudiosAdd", estudio.documento);

            if (!System.IO.File.Exists(rutaFisica))
            {
                return NotFound("El archivo no existe físicamente.");
            }

            var tipoContenido = "application/pdf"; // Puedes hacerlo dinámico si lo necesitas
            var nombreDescarga = estudio.documento;

            var bytes = await System.IO.File.ReadAllBytesAsync(rutaFisica);
            return File(bytes, tipoContenido, nombreDescarga);
        }

        [HttpGet("Estudios/SubirArchivos/{id}")]
        public async Task<IActionResult> SubirArchivos(int id)
        {
            var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id);

            if (estudio == null)
                return NotFound();

            ViewBag.TituloCurso = estudio.carrera;
            return View(estudio); // Puedes usar un modelo simple si solo necesitas el ID
        }
        [HttpPost("Estudios/SubirArchivos/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirArchivos(int id, IFormFile archivo)
        {
            var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id);

            if (estudio == null)
                return NotFound();

            if (archivo != null && archivo.Length > 0)
            {
                string carpeta = "EstudiosAdd";
                string nombreArchivo = $"Estudio_{id}_{Path.GetFileName(archivo.FileName)}";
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

                estudio.documento = nombreArchivo;
                estudio.ruta = $"/{carpeta}/{nombreArchivo}";

                await _repositorioEstudios.ModificarAsync(estudio);
            }

            return RedirectToAction("Detalles", "RH", new { id = estudio.id_empleado, tab = "estudios" });
        }

        [HttpPost("Estudios/EliminarArchivoConfirmado")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarArchivoConfirmado(int id)
        {
            var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id);
            if (estudio == null)
                return NotFound();

            if (!string.IsNullOrEmpty(estudio.documento))
            {
                string nombreArchivo = Path.GetFileName(estudio.documento); // asegurarse de que no venga con ruta

                var rutaArchivo = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EstudiosAdd", nombreArchivo);

                if (System.IO.File.Exists(rutaArchivo))
                {
                    System.IO.File.Delete(rutaArchivo);
                }

                estudio.documento = null;
                estudio.ruta = null;

                await _repositorioEstudios.ModificarAsync(estudio);
            }

            return RedirectToAction("Detalles", "RH", new { id = estudio.id_empleado, tab = "estudios" });
        }

        [HttpGet("Estudios/Edit/{id_estudio}")]
        public async Task<IActionResult>Edit(int id_estudio)
        {
            var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id_estudio);

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(estudio.id_empleado);
            

            var model = new Estudios
            {
                id_estudio = estudio.id_estudio,  // Asegúrate de que esta propiedad esté correctamente asignada
                institucion = estudio.institucion,
                tipo_estudio = estudio.tipo_estudio,
                carrera = estudio.carrera,
                grado_obtenido = estudio.grado_obtenido,
                fecha_inicio = estudio.fecha_inicio,
                fecha_fin = estudio.fecha_fin,
                titulado = estudio.titulado,
                num_cedula = estudio.num_cedula,
                promedio = estudio.promedio,
                documento = estudio.documento,
                observaciones = estudio.observaciones,
                id_empleado = empleado.id_empleado
            };

            return View(model);
        }

        [HttpPost("Estudios/Edit")]
        public async Task<IActionResult>Edit(int id_estudio, Estudios estudios)
        {
            try
            {
                var estudio = await _repositorioEstudios.ObtenerPorIdAsync(id_estudio);

                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(estudios.id_empleado);
                ViewBag.id_empleado = empleado.id_empleado;
                ViewBag.num_empleado = empleado?.num_empleado;
                ViewBag.nombre_empleado = empleado?.nombre_completo;

                await _repositorioEstudios.ModificarAsync(estudios);
                return Redirect(Url.Action("Detalles", "RH", new { id = empleado.id_empleado }) + "#estudio");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el estudio: {ex.Message}");
                return View(estudios);
            }
        }



        [HttpGet("Delete/{id_estudio}")]
        public async Task<IActionResult>Delete(int id_estudio)
        {
            var estudio = await _repositorioEstudios.ObtenerDetalleAsync(id_estudio);
            if (estudio == null)
            {
                return NotFound();
            }
            return View(estudio);
        }

        // POST: CursosController/Delete/5
        [HttpPost("~/Estudios/Delete/{id_estudio}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_estudio, IFormCollection collection)
        {
            try
            {
                await _repositorioEstudios.Eliminar(id_estudio);
                return RedirectToAction(nameof(Estudios));
            }
            catch
            {
                return View();
            }
        }


        [HttpGet("Details")]
        public async Task<IActionResult>Details(int id_estudio)
        {
            // Obtener el curso según el ID
            var estudio = await _repositorioEstudios.ObtenerDetalleAsync(id_estudio);
            empleados? empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(estudio.id_empleado);
            ViewBag.id_empleado = estudio.id_empleado;
            ViewBag.num_empleado = empleado?.num_empleado ?? "Empleado no encontrado";
            ViewBag.nombre_empleado = empleado?.nombre_completo ?? "Empleado no encontrado";

            return View(estudio);
        }



    }
}
