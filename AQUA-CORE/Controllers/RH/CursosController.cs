using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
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
            [HttpGet("RH/Cursos/Create")]
            public ActionResult Create(int id_empleado)
            {
            Cursos curso = new Cursos();
            curso.id_empleado = id_empleado;
                return View(curso);
            }

            // POST: CursosController/Create
            [HttpPost("RH/Cursos/Create")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(Cursos curso)
            {
            try
            {
                await _repositorioCursos.CrearAsync(curso);
                return RedirectToAction("Cursos", new {id= curso.id_empleado});

                

                    }


            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
                return View(curso);
            }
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
                nombre = curso.nombre,
                fecha = curso.fecha,
                horas = curso.horas,
                tipo = curso.tipo,
                titulo = curso.titulo,
                documento = curso.documento,
                descripcion = curso.descripcion,
                id_empleado = empleado.id_empleado, 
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

      
