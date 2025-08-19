using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.RH;
using AQUA_CORE.ViewsModels.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AQUA_CORE.Controllers.RH
{
    public class VacacionesController : Controller
    {
       
    
        private readonly IRepositorioVacaciones _repositorioVacaciones;
        private readonly IRepositorioEmpleado _repositorioEmpleado;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioVacacionesemp _repositorioVacacionesemp;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IRepositorioGestionPuestos _repositoriogpuestos;
        private readonly IRepositorioDepartamentos _repositorioDepartamentos;
        private readonly IRepositorioc_puesto _repositorioc_Puesto;

        public VacacionesController(IRepositorioVacaciones repositorioVacaciones, IRepositorioEmpleado repositorioEmpleado, IRepositorioVacacionesemp repositorioVacacionesemp, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService, IRepositorioGestionPuestos _repositoriogpuestos, IRepositorioDepartamentos _repositorioDepartamentos, IRepositorioc_puesto _repositorioc_Puesto)
        {
            _repositorioVacaciones = repositorioVacaciones;
            _repositorioEmpleado = repositorioEmpleado;
            _repositorioVacacionesemp = repositorioVacacionesemp;
            _datosEmpresaService = datosEmpresaService; 
            //_repositoriogpuestos = repositoriogpuestos;

            _pdfService = pdfService;
        }

        [HttpGet("RH/Vacaciones/Vacaciones")]
        public async Task<IActionResult> Vacaciones(string? nombreEmpleado, string? tipo, int? mes, int? anio, int page = 1)
        {
            int pageSize = 10;

            // Usamos el nuevo método con filtros
            var listadoCompleto = await _repositorioVacacionesemp.ObtenerListadoVacacionesEmp(nombreEmpleado, tipo, mes, anio);

            var totalPages = (int)Math.Ceiling(listadoCompleto.Count() / (double)pageSize);
            var paginados = listadoCompleto.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // Guardamos valores en el ViewBag para que persistan en el formulario
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.NombreEmpleado = nombreEmpleado;
            ViewBag.Tipo = tipo;
            ViewBag.Mes = mes;
            ViewBag.Anio = anio;

            return View(paginados);
        }

        [HttpGet("RH/Vacaciones/Detalles")]
        public async Task<IActionResult> Detalles(int id_permiso)
        {
            var detalle = await _repositorioVacacionesemp.ObtenerDetalleAsync(id_permiso);
            if (detalle == null)
            {
                return NotFound();
            }
            return View(detalle);
        }
        public Task<Vacacionesemp> ObtenerDetalleAsync(int id_permiso)
        {
            throw new NotImplementedException();
        }

        // GET: Vacaciones/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Obtener lista de empleados
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            ViewBag.Empleados = new SelectList(
                empleados,
                "id_empleado",
                "nombre_completo"
            );

            // Pre‑inicializar fecha solicitada a hoy
            var model = new vacaciones
            {
                fecha_solicitada = DateTime.Now.Date,
                fecha_inicio = DateTime.Now.Date,
                fecha_fin = DateTime.Now.Date
            };

            return View(model);
        }

        // POST: Vacaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(vacaciones vacacion)
        {
                var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
                ViewBag.Empleados = new SelectList(
                    empleados,
                    "id_empleado",
                    "nombre_completo",
                    vacacion.id_empleado
                );
          
            // Crear la solicitud en la base de datos
            await _repositorioVacaciones.CrearAsync(vacacion);

            // Redirigir al listado, asumiendo que tu acción se llama "Index" o "Vacaciones"
            return RedirectToAction("Vacaciones", "Vacaciones");
        }


        // GET: Vacaciones/Edit/5
        public async Task<IActionResult> Edit(int? id_permiso)
        {
            var vacaciones2= await _repositorioVacaciones.ObtenerDetalleAsync((int)id_permiso); 
            if (id_permiso == null) return NotFound();

            // Obtener lista de empleados
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            ViewBag.Empleados = new SelectList(
                empleados,
                "id_empleado", 
                "nombre_completo"
            );
            return View(vacaciones2);
        }

        // POST: Vacaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id_permiso, [Bind("id_permiso,id_empleado,tipo,fecha_solicitada,fecha_inicio,fecha_fin")] vacaciones vacaciones)
        {
            if (id_permiso != vacaciones.id_permiso) return NotFound();

                try
                {
                    await _repositorioVacaciones.ModificarAsync(vacaciones);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VacacionesExists(vacaciones.id_permiso)) return NotFound();
                    else throw;
                }

            return RedirectToAction("Vacaciones", "Vacaciones");
        }

        // GET: Vacaciones/CambiarEstado/5
        public async Task<IActionResult> CambiarEstado(int? id_permiso)
        {
            if (id_permiso == null) return NotFound();

            var vacaciones = await _repositorioVacaciones.ObtenerDetalleAsync((int)id_permiso);
            if (vacaciones == null) return NotFound();

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(vacaciones.id_empleado);
            ViewBag.NombreEmpleado = empleado?.nombre_completo ?? "Empleado no encontrado";

            return View(vacaciones);
        }
        // POST: Vacaciones/CambiarEstado/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id_permiso, [Bind("id_permiso,estado,goce_sueldo,autorizo,fecha_autorizacion")] vacaciones vacaciones)
        {
            if (id_permiso != vacaciones.id_permiso) return NotFound();


                try
                {
                    await _repositorioVacaciones.ModificarEstado(vacaciones);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VacacionesExists(vacaciones.id_permiso)) return NotFound();
                    else throw;
                }

            return RedirectToAction("Vacaciones", "Vacaciones");
        }

        private bool VacacionesExists(int id_permiso)
        {
            throw new NotImplementedException();
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var permiso = await _repositorioVacaciones.ObtenerDetalleAsync(id);
            if (permiso == null)
            {
                return NotFound();
            }
            return View(permiso);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioVacaciones.Eliminar(id);
                return RedirectToAction(nameof(Vacaciones));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el permiso: {ex.Message}");
                return View();
            }
        }


        // Página con el calendario
        [HttpGet]
        public IActionResult CalendarioVacaciones()
        {
            return View();
        }

        // Endpoint que devuelve los eventos en JSON para FullCalendar
        [HttpGet]
        public async Task<JsonResult> GetEvents()
        {
            var vacs = await _repositorioVacaciones.GetAllAsync(); // devuelve List<vacaciones>
            var events = vacs.Select(v => new {
                id = v.id_permiso,
                title = $"{v.tipo} ({v.estado})",
                start = v.fecha_inicio.ToString("yyyy-MM-dd"),
                // FullCalendar usa end **exclusivo**, por eso le sumamos 1 día
                end = v.fecha_fin.AddDays(1).ToString("yyyy-MM-dd"),
                color = GetColor(v.estado)
            });
            return Json(events);
        }

        // Mapeo de colores según estado
        private string GetColor(string estado)
        {
            return estado?.ToLower() switch
            {
                "solicitado" => "#FFC107", // amarillo
                "autorizado" => "#28A745", // verde
                "denegado" => "#DC3545", // rojo
                "no aplicado" => "#6C757D", // gris
                "aplicado" => "#007BFF", // azul
                _ => "#17A2B8"  // info
            };
        }

        [HttpGet("RH/Vacaciones/ImprimirExcel")]
        public async Task<IActionResult> ImprimirExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var vacaciones = await _repositorioVacacionesemp.ObtenerListadoVacacionesEmp(null, null, null, null); // O aplica filtros

                var stream = await _repositorioVacacionesemp.GenerarCatalogoVacacionesExcelAsync(vacaciones, datosEmpresa.NombreEmpresa);

                return File(stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"vacaciones_empleados_{DateTime.Now:yyyyMMdd}.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al generar el archivo Excel: {ex.Message}";
                return View("Error");
            }
        }

    }


}


 
