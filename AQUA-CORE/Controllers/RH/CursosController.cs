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
        [HttpGet("RH/Cursos/Index")]
        public async Task<IActionResult> Index(int id_empleado ,string sortOrder, string search, int page = 1, int pageSize = 10)
            {
                // Obtener la lista de cursos desde el repositorio
                IEnumerable<Cursos> listadoCursos = await _repositorioCursos.ObtenerListado(id_empleado);

                // Aplicar filtros de búsqueda
                if (!string.IsNullOrWhiteSpace(search))
                {
                    listadoCursos = listadoCursos.Where(c => c.nombre.Contains(search) || c.institucion.Contains(search));
                }

                // Paginación
                int count = listadoCursos.Count();
                ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
                ViewBag.CurrentPage = page;

                IEnumerable<Cursos> cursosPag = listadoCursos
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Pasar los filtros actuales a la vista para mantenerlos en los inputs
                ViewBag.CurrentSearch = search;
                ViewBag.CurrentSort = sortOrder;

                return View(cursosPag);
            }

            // GET: CursosController/Details/5
            [HttpGet("RH/Cursos/Detalles/{id}")]
            public async Task<IActionResult> Details(int id_empleado)
            {
                // Obtener el curso según el ID
                var curso = await _repositorioCursos.ObtenerListado(id_empleado);

                if (curso == null)
                {
                    return NotFound();
                }

                return View(curso);
            }

            // GET: CursosController/Create
            [HttpGet("RH/Cursos/Create")]
            public ActionResult Create()
            {
                return View();
            }

            // POST: CursosController/Create
            [HttpPost("RH/Cursos/Create")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(Cursos curso)
            {
                try
                {
                    if (ModelState.IsValid)
                    {
                        await _repositorioCursos.CrearAsync(curso);
                        return RedirectToAction(nameof(Index));
                    }
                    return View(curso);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
                    return View(curso);
                }
            }

           
           
            

           
            [HttpGet("RH/Cursos/Eliminar/{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var curso = await _repositorioCursos.ObtenerDetalleAsync(id);
                if (curso == null)
                {
                    return NotFound();
                }
                return View(curso);
            }

            // POST: CursosController/Delete/5
            [HttpPost("RH/Cursos/Eliminar/{id}")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Delete(int id, IFormCollection collection)
            {
                try
                {
                    await _repositorioCursos.Eliminar(id);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    return View();
                }
            }
        }
    }

      
