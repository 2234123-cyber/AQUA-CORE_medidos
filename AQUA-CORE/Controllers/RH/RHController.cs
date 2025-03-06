using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Mvc;
using static AQUA_CORE.Controllers.RH.RHController;

namespace AQUA_CORE.Controllers.RH
{
    public class RHController : Controller
    {
        private readonly IRespositorioDatosEmpresa _repositorioempresa;
        private readonly IRepositorioEstados _repositorioestado;
        private readonly IRepositorioEmpleado _repositorioempleado;

        public RHController(IRespositorioDatosEmpresa repositorioempresa, IRepositorioEstados repositorioestado, IRepositorioEmpleado repositorioempleado)
        {
            _repositorioempresa = repositorioempresa;
            _repositorioestado = repositorioestado;
            _repositorioempleado = repositorioempleado;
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



        [HttpGet("RH/Detalles/{id}")]
        public async Task<IActionResult> Detalles(int id)
        {
            // Obtiene el empleado según el ID
            var empleado = await _repositorioempleado.ObtenerEmpleadoPorId(id);

           
            if (empleado == null)
            {
                return NotFound(); 
            }
            return View(empleado); 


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
        public async Task<IActionResult> Suspender(int id_empleado, bool estatus)
        {
            // Verificar si el empleado existe
            bool existe = await _repositorioempleado.ExisteEmpleado(id_empleado);

            if (!existe)
            {
                return NotFound(); 
            }

           
            var empleado = await _repositorioempleado.ObtenerEmpleadoPorId(id_empleado);

            if (empleado == null)
            {
                return NotFound(); // Si no se encuentra el empleado, devolver 404
            }

           
            empleado.estatus = estatus;

            
            await _repositorioempleado.ActualizarEmpleado(empleado);

           
            return RedirectToAction("Index");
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
        public async Task<IActionResult> Activar(int id_empleado, bool estatus)
        {
            // Verificar si el empleado existe
            bool existe = await _repositorioempleado.Activar(id_empleado);

            if (!existe)
            {
                return NotFound();
            }


            var empleado = await _repositorioempleado.ObtenerEmpleadoPorId(id_empleado);

            if (empleado == null)
            {
                return NotFound(); // Si no se encuentra el empleado, devolver 404
            }


            empleado.estatus = estatus;


            await _repositorioempleado.ActualizarEmpleado(empleado);


            return RedirectToAction("Index");
        }
    }
}






