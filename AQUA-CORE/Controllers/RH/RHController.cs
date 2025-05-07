using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.RH;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Mvc;
using static AQUA_CORE.Controllers.RH.RHController;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Controllers.RH
{
    public class RHController : Controller
    {
        private readonly IRespositorioDatosEmpresa _repositorioempresa;
        private readonly IRepositorioEstados _repositorioestado;
        private readonly IRepositorioEmpleado _repositorioempleado;
        private readonly IRepositorioExperiencia _repositorioExperiencia;
        private readonly IRepositorioEstudios _repositorioEstudio;
        private readonly IRepositorioCursos _repositorioCurso;
        private readonly IRepositorioReferencias _repositorioReferencia;
        private readonly IRepositorioDocumentos _repositorioDocumento;
        public RHController(IRespositorioDatosEmpresa repositorioempresa, IRepositorioEstados repositorioestado, IRepositorioEmpleado repositorioempleado, IRepositorioExperiencia repositorioExperiencia, IRepositorioEstudios repositorioEstudio, IRepositorioCursos repositorioCurso, IRepositorioReferencias repositorioReferencia, IRepositorioDocumentos repositorioDocumentos)
        {
            _repositorioempleado = repositorioempleado;
            _repositorioempresa = repositorioempresa;
            _repositorioestado = repositorioestado;
            _repositorioExperiencia = repositorioExperiencia;
            _repositorioEstudio = repositorioEstudio;
            _repositorioReferencia = repositorioReferencia;
            _repositorioCurso = repositorioCurso;
            _repositorioDocumento = repositorioDocumentos;

        }
        
        [HttpGet("RH/Index")]
        public async Task<IActionResult> Index(
            string sortOrder,
            string search,     // Filtro para número de empleado, nombre, curp, rfc
           
            int page = 1,
            int pageSize = 10)
        {
            // Obtiene la lista completa desde el repositorio
            IEnumerable<VEmpleados> listadoEmpleados = await _repositorioempleado.ObtenerListadov();

            // Aplicar filtros de búsqueda
            if (!string.IsNullOrWhiteSpace(search))
            {
                listadoEmpleados = await _repositorioempleado.ObtenerListadov(search);
            }
            else {listadoEmpleados = await _repositorioempleado.ObtenerListadov(); }
            
            // Paginación
            int count = listadoEmpleados.Count();
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            IEnumerable<VEmpleados> empleadosPag = listadoEmpleados
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pasar los filtros actuales a la vista para mantenerlos en los inputs
            ViewBag.CurrentSearch = search;     
            ViewBag.CurrentSort = sortOrder;

            return View(empleadosPag);
        }



            [HttpGet("RH/Editar/{id}")]
        public async Task<IActionResult> Editar(int id)
        {
            var listaestado = await _repositorioestado.ObtenerListado();
            ViewBag.IDEstado = listaestado;
            var Empleado = await _repositorioempleado.ObtenerDetalleAsync(id);
            if (Empleado == null)
            {
                return NotFound();
            }
            return View(Empleado);
        }

        [HttpPost("RH/Editar/{id}")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Editar(int id, empleados empleado)
            {
            var listaestado = await _repositorioestado.ObtenerListado();
            ViewBag.IDEstado = listaestado;
            if (id != empleado.id_empleado)
                {
                    return BadRequest(); 
                }

                if (ModelState.IsValid)
                {
                   
                    try
                    {
                        await _repositorioempleado.ActualizarEmpleado(empleado); 
                    }
                    catch (Exception)
                    {
                        if (!await _repositorioempleado.ExisteEmpleado(id))
                        {
                            return NotFound(); 
                        }
                        else
                        {
                            throw; 
                        }
                    }
                    return RedirectToAction(nameof(Index)); 
                }

                
                return View(empleado);
            }


        public async Task<ActionResult> CreateAsync()
        {
            var listaestado = await _repositorioestado.ObtenerListado();
            ViewBag.IDEstado = listaestado;
            return View();
        }

        // POST: DescuentosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(empleados empleado)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioempleado.CrearAsync(empleado);
                    return RedirectToAction(nameof(Index));
                }
                return View(empleado);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el descuento: {ex.Message}");
                return View(empleado);
            }
        }



        //[HttpGet("RH/Detalles/{id}")]
        //public async Task<IActionResult> Detalles(int id)
        //{
        //    // Obtiene el empleado según el ID
        //    var empleado = await _repositorioempleado.ObtenerEmpleadoPorId(id);


        //    if (empleado == null)
        //    {
        //        return NotFound(); 
        //    }
        //    return View(empleado); 


        //}


        [HttpGet("RH/Detalles/{id}")]
        public async Task<IActionResult> Detalles(int id)
        {
            // Obtiene el empleado según el ID
             EmpleadoDetallesViewModel detallemodel = new EmpleadoDetallesViewModel();

            var empleado = await _repositorioempleado.ObtenerEmpleadoPorId(id);
            var experiencia = await _repositorioExperiencia.ObtenerListado(id);
            var estudios = await _repositorioEstudio.ObtenerListado(id);
            var cursos = await _repositorioCurso.ObtenerListado(id);
            var referencia = await _repositorioReferencia.ObtenerListado(id);
            var documento = await _repositorioDocumento.ObtenerListado(id);

            detallemodel.Empleado = empleado;
            detallemodel.Experiencias = experiencia.ToList();
            detallemodel.Estudios = estudios.ToList();
            detallemodel.Cursos = cursos.ToList();
            detallemodel.Referencias = referencia.ToList();
            detallemodel.Documento = documento.ToList();

            if (empleado != null)
            {
                ViewBag.id_empleado = empleado.id_empleado;
            }
            else
            {
                ViewBag.id_empleado = 0; // o cualquier valor por defecto o dejarlo sin asignar
            }
            if (detallemodel == null)
            {
                return NotFound();
            }
            return View(detallemodel); 

        }

        public async Task<IActionResult> Suspender(int id)
        {
            // Verificar si el empleado existe utilizando el repositorio
            bool existe = await _repositorioempleado.ExisteEmpleado(id);

            if (!existe)
            {
                return NotFound(); // Si el empleado no existe, devolver 404
            }

            // Obtener la información del empleado para mostrar en la vista
            var empleado = await _repositorioempleado.ObtenerEmpleadoPorId(id);

            
            if (empleado == null)
            {
                return NotFound();
            }

            
            return View(empleado);
        }


        [HttpPost]
        public async Task<IActionResult> Suspender(int id, bool estatus)
        {
            try
            {
                await _repositorioempleado.Suspender(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }

        }
        public async Task<IActionResult> Activar(int id)
        {
            // Verificar si el empleado existe utilizando el repositorio
            bool existe = await _repositorioempleado.ExisteEmpleado(id);

            if (!existe)
            {
                return NotFound(); // Si el empleado no existe, devolver 404
            }

            // Obtener la información del empleado para mostrar en la vista
            var empleado = await _repositorioempleado.ObtenerEmpleadoPorId(id);


            if (empleado == null)
            {
                return NotFound();
            }


            return View(empleado);
        }


        [HttpPost]
        public async Task<IActionResult> Activar(int id, bool estatus)
        {
            try
            {
                await _repositorioempleado.Activar(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }

    }
}
}






