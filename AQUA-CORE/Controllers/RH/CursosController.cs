using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace AQUA_CORE.Controllers.RH
{
        public class CursosController : Controller
        {
            private readonly IRepositorioCursos _repositorioCursos;
            private readonly IRepositorioEmpleado _repositorioEmpleado;

            public CursosController(IRepositorioCursos repositorioCursos, IRepositorioEmpleado repositorioEmpleado)
            {
                _repositorioCursos = repositorioCursos;
                _repositorioEmpleado = repositorioEmpleado;
            }

        // GET: CursosController
        [HttpGet("RH/Cursos/Cursos")]
        public async Task<IActionResult> Cursos(int? page, int id)
        {
            var curso = await _repositorioCursos.ObtenerListado(id);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedCajas = curso
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(curso.Count() / (double)pageSize);

            return View(pagedCajas);
        }


        // GET: CursosController/Details/5
        [HttpGet("~/Cursos/Detalles/{id_curso}")]
            public async Task<IActionResult> Details(int id_curso)
            {
                // Obtener el curso según el ID
                var curso = await _repositorioCursos.ObtenerDetalleAsync(id_curso);

                if (curso == null)
                {
                    return NotFound();
                }

                return View(curso);
            }

        // GET: CursosController/Create
        [HttpGet("~/Cursos/Create")]
        public async Task<IActionResult> Create(int id_empleado)
        {
            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(id_empleado);
            ViewBag.id_empleado = id_empleado;
            ViewBag.nombre_empleado = empleado.nombre_completo;
            if (empleado == null)
            {
                return NotFound();
            }
            Cursos curso = new Cursos
            {
                id_empleado = id_empleado,
            };

            return View(curso);
        }

        [HttpPost("~/Cursos/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cursos curso, IFormFile documento)
        {
            try
            {
                if (documento != null && documento.Length > 0)
                {
                    string carpeta = "CursosAdd";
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

                    curso.documento = nombreArchivo;
                    curso.ruta = $"/{carpeta}/{nombreArchivo}"; // ruta relativa para poder acceder desde navegador
                }

                await _repositorioCursos.CrearAsync(curso);
                return Redirect(Url.Action("Detalles", "RH", new { id = curso.id_empleado }) + "#cursos");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(curso.id_empleado);
                ViewBag.id_empleado = curso.id_empleado;
                ViewBag.nombre_empleado = empleado?.nombre_completo;
                return View(curso);
            }
        }

        [HttpGet("~/Cursos/Descargar/{id}")]
        public async Task<IActionResult> Descargar(int id)
        {
            var curso = await _repositorioCursos.ObtenerPorIdAsync(id); // Ajusta esto según tu repositorio

            if (curso == null || string.IsNullOrEmpty(curso.ruta))
            {
                return NotFound("Archivo no encontrado");
            }

            var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "CursosAdd", curso.documento);

            if (!System.IO.File.Exists(rutaFisica))
            {
                return NotFound("El archivo no existe físicamente.");
            }

            var tipoContenido = "application/pdf"; // Puedes hacerlo dinámico si lo necesitas
            var nombreDescarga = curso.documento;

            var bytes = await System.IO.File.ReadAllBytesAsync(rutaFisica);
            return File(bytes, tipoContenido, nombreDescarga);
        }

       

        [HttpGet("~/Cursos/SubirArchivo/{id}")]
        public async Task<IActionResult> SubirArchivo(int id)
        {
            var curso = await _repositorioCursos.ObtenerPorIdAsync(id);

            if (curso == null)
                return NotFound();

            ViewBag.TituloCurso = curso.titulo;
            return View(curso); // Puedes usar un modelo simple si solo necesitas el ID
        }
        [HttpPost("~/Cursos/SubirArchivo/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirArchivo(int id, IFormFile archivo)
        {
            var curso = await _repositorioCursos.ObtenerPorIdAsync(id);

            if (curso == null)
                return NotFound();

            if (archivo != null && archivo.Length > 0)
            {
                string carpeta = "CursosAdd";
                string nombreArchivo = $"Curso_{id}_{Path.GetFileName(archivo.FileName)}";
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

                curso.documento = nombreArchivo;
                curso.ruta = $"/{carpeta}/{nombreArchivo}";

                await _repositorioCursos.ModificarAsync(curso);
            }

            return RedirectToAction("Detalles", "RH", new { id = curso.id_empleado, tab = "cursos" });
        }

        [HttpPost("~/Cursos/EliminarArchivoConfirmado")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarArchivoConfirmado(int id)
        {
            var curso = await _repositorioCursos.ObtenerPorIdAsync(id);
            if (curso == null)
                return NotFound();

            if (!string.IsNullOrEmpty(curso.documento))
            {
                string nombreArchivo = Path.GetFileName(curso.documento); // asegurarse de que no venga con ruta

                var rutaArchivo = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "CursosAdd", nombreArchivo);

                if (System.IO.File.Exists(rutaArchivo))
                {
                    System.IO.File.Delete(rutaArchivo);
                }

                curso.documento = null;
                curso.ruta = null;

                await _repositorioCursos.ModificarAsync(curso);
            }

            return RedirectToAction("Detalles", "RH", new { id = curso.id_empleado, tab = "cursos" });
        }

        [HttpGet("~/Cursos/Delete/{id_curso}")]
            public async Task<IActionResult> Delete(int id_curso)
            {
                var curso = await _repositorioCursos.ObtenerDetalleAsync(id_curso);
                if (curso == null)
                {
                    return NotFound();
                }
                return View(curso);
            }

            // POST: CursosController/Delete/5
            [HttpPost("~/Cursos/Delete/{id_curso}")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Delete(int id_curso, IFormCollection collection)
            {
                try
                {
                    await _repositorioCursos.Eliminar(id_curso);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    return View();
                }
            }





        [HttpGet("~/Cursos/Edit/{id_curso}")]
        public async Task<IActionResult> Edit(int id_curso)
        {
            var curso = await _repositorioCursos.ObtenerPorIdAsync(id_curso);
            if (curso == null)
            {
                return NotFound();
            }

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(curso.id_empleado);
            if (empleado == null)
            {
                return NotFound();
            }

            
            var model = new Cursos
            {
                id_curso = curso.id_curso,
                institucion = curso.institucion,
                fecha = curso.fecha,
                horas = curso.horas,
                tipo = curso.tipo,
                titulo = curso.titulo,
                descripcion = curso.descripcion,
                documento = curso.documento,
                ruta = curso.ruta,
                id_empleado = empleado.id_empleado
            };

            return View(model);
        }

        [HttpPost("~/Cursos/Edit/{id_curso}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id_curso, Cursos cursos)
        {
            try
            {
                var curso = await _repositorioCursos.ObtenerPorIdAsync(id_curso);
                if (curso == null)
                {
                    return NotFound();
                }

                if (id_curso != cursos.id_curso)
                {
                    return NotFound();
                }

               
                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(cursos.id_empleado);
                if (empleado == null)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioCursos.ModificarAsync(cursos);
                    return RedirectToAction(nameof(Index), new { id = empleado.id_empleado });
                }

                return View(cursos);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el curso: {ex.Message}");
                return View(cursos);
            }
        }




    }
}

      
