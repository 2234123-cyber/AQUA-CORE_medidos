using AQUA_CORE.Servicios.RH;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models.rh;

using AQUA_CORE.ViewsModels.RH;

namespace AQUA_CORE.Controllers.RH
{
    public class gestion_puestosController : Controller
    {
        private readonly IRepositorioGestionPuestos _repositoriogpuestos;
        private readonly IRepositorioEmpleado _repositorioEmpleado;
        private readonly IRepositorioDepartamentos _repositorioDepartamentos;
        private readonly IRepositorioc_puesto _repositorioc_Puesto;

        public gestion_puestosController(
            IRepositorioGestionPuestos repositoriogpuestos,
            IRepositorioEmpleado repositorioEmpleado,
            IRepositorioDepartamentos repositorioDepartamentos,
            IRepositorioc_puesto repositorioc_Puesto)
        {
            _repositoriogpuestos = repositoriogpuestos;
            _repositorioEmpleado = repositorioEmpleado;
            _repositorioDepartamentos = repositorioDepartamentos;
            _repositorioc_Puesto = repositorioc_Puesto;
        }

        [HttpGet()]
        public async Task<IActionResult> Index(
            string sortOrder,
            string search,     // Filtro para número de empleado, nombre, curp, rfc
            int page = 1,
            int pageSize = 10)
        {
                // Obtiene la lista completa desde el repositorio
                IEnumerable<GestionPuestoViewModel> listaGPuestos = await _repositoriogpuestos.VObtenerListado();
                // Aplicar filtros de búsqueda
                if (!string.IsNullOrWhiteSpace(search))
                {
                listaGPuestos = await _repositoriogpuestos.VObtenerListado(search);
                }
                else { listaGPuestos = await _repositoriogpuestos.VObtenerListado(); }

                // Paginación
                int count = listaGPuestos.Count();
                ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
                ViewBag.CurrentPage = page;

                IEnumerable<GestionPuestoViewModel> gpuestosPag = listaGPuestos
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Pasar los filtros actuales a la vista para mantenerlos en los inputs
                ViewBag.CurrentSearch = search;
                ViewBag.CurrentSort = sortOrder;

                return View(gpuestosPag);
        }


        private async Task CargarCombosAsync()
        {
            var empleados = await _repositorioEmpleado.ObtenerTodosAsync();
            var departamentos = await _repositorioDepartamentos.ObtenerTodosAsync();
            var puestos = await _repositorioc_Puesto.ObtenerTodosAsync();

            ViewBag.Empleados = empleados.Select(e => new SelectListItem
            {
                Value = e.id_empleado.ToString(),
                Text = e.nombre_completo
            });

            ViewBag.Departamentos = departamentos.Select(d => new SelectListItem
            {
                Value = d.idDepartamento.ToString(),
                Text = d.NombreDepartamento
            });
            ViewBag.Puestos = puestos.Select(p => new SelectListItem
            {
                Value = p.id_puesto.ToString(),
                Text = p.nom_puesto
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var departamentos = await _repositorioDepartamentos.ObtenerDepartamentos();
                var puestos = await _repositorioc_Puesto.ObtenerTodos();
                var Empleados = await _repositorioEmpleado.ObtenerListado();

                ViewBag.Departamento = new SelectList(departamentos, "idDepartamento", "NombreDepartamento"); 
                ViewBag.Puestos = new SelectList(puestos, "id_puesto", "nom_puesto");
                ViewBag.Empleados = new SelectList(Empleados, "id_empleado", "nombre_completo");

                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los catálogos: {ex.Message}");
                return RedirectToAction("gestion_puestos");
            }
        }


        [HttpPost()]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(gestion_puestos modelo, IFormFile documento)
        {
            try
            {
                var departamentos = await _repositorioDepartamentos.ObtenerDepartamentos();
                var puestos = await _repositorioc_Puesto.ObtenerTodos();
                var Empleados = await _repositorioEmpleado.ObtenerListado();

                ViewBag.Departamento = new SelectList(departamentos, "idDepartamento", "NombreDepartamento");
                ViewBag.Puestos = new SelectList(puestos, "id_puesto", "nom_puesto");
                ViewBag.Empleados = new SelectList(Empleados, "id_empleado", "nombre_completo");

                if (documento != null && documento.Length > 0)
                {
                    string carpeta = "GestionPuestosAdd";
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

                    modelo.documento = nombreArchivo;
                    modelo.ruta = $"/{carpeta}/{nombreArchivo}"; // ruta relativa para poder acce

                }
                await _repositoriogpuestos.CrearAsync(modelo);
                return View(modelo);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el puesto: {ex.Message}");

                // ❗ Recargar ViewBags también aquí
                var departamentos = await _repositorioDepartamentos.ObtenerDepartamentos();
                var puestos = await _repositorioc_Puesto.ObtenerTodos();
                var Empleados = await _repositorioEmpleado.ObtenerListado();

                ViewBag.Departamento = new SelectList(departamentos, "idDepartamento", "NombreDepartamento");
                ViewBag.Puestos = new SelectList(puestos, "id_puesto", "nom_puesto");
                ViewBag.Empleados = new SelectList(Empleados, "id_empleado", "nombre_completo");

                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id_gestionpuesto)
        {
            var evaluacion = await _repositoriogpuestos.ObtenerPorIdAsync(id_gestionpuesto);
            if (evaluacion == null)
                return NotFound();

            await CargarCombosAsync();
            return View(evaluacion);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(gestion_puestos modelo, IFormFile documento)
        {

            await CargarCombosAsync();
            try
            {
                var modeloExistente = await _repositoriogpuestos.ObtenerPorIdAsync(modelo.id_gestionpuesto);
                if (modeloExistente == null)
                {
                    return NotFound();
                }
                // Si suben un nuevo documento, lo procesamos
                if (documento != null && documento.Length > 0)
                {
                    string nombreArchivo = Path.GetFileName(documento.FileName);
                    string carpetaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "GestionPuestosAdd");

                    if (!Directory.Exists(carpetaDestino))
                        Directory.CreateDirectory(carpetaDestino);

                    string rutaFisica = Path.Combine(carpetaDestino, nombreArchivo);
                    using (var stream = new FileStream(rutaFisica, FileMode.Create))
                    {
                        await documento.CopyToAsync(stream);
                    }

                    modelo.documento = nombreArchivo;
                    modelo.ruta = $"/GestionPuestosAdd/{nombreArchivo}";
                }
                else
                {
                    // Si no subieron archivo, conservar el existente
                    modelo.documento = modeloExistente.documento;
                    modelo.ruta = modeloExistente.ruta;
                }

                await _repositoriogpuestos.ModificarAsync(modelo);
                return RedirectToAction("Index");
            }
            catch (Exception err)
            {
                Console.WriteLine(err.ToString());
                ViewBag.Error = err.ToString();
                return View(modelo);

            }
        }

        [HttpGet()]
        public async Task<IActionResult> Details(int id_gestionpuesto)
        {
            var puesto = await _repositoriogpuestos.VObtenerDetallePorIdAsync(id_gestionpuesto);
            if (puesto == null)
            {
                return NotFound();
            }

            return View(puesto);
        }

        [HttpGet()]
        public async Task<IActionResult> Delete(int id_gestionpuesto)
        {
            var puesto = await _repositoriogpuestos.VObtenerDetallePorIdAsync(id_gestionpuesto);
            if (puesto == null)
            {
                return NotFound();
            }
            return View(puesto);
        }

        
        [HttpGet()]
        public async Task<IActionResult> SubirArchivos(int id_gestionpuesto)
        {
            var gpuesto = await _repositoriogpuestos.ObtenerPorIdAsync(id_gestionpuesto);
            if (gpuesto == null)
                return NotFound();

            ViewBag.Documento = gpuesto.id_gestionpuesto;
            return View(gpuesto);
        }

        [HttpPost("~/Puestos/SubirArchivos/{id_gestionpuesto}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirArchivos(int id_gestionpuesto, IFormFile archivo)
        {
            var gpuesto = await _repositoriogpuestos.ObtenerPorIdAsync(id_gestionpuesto);
            if (gpuesto == null)
                return NotFound();

            if (archivo != null && archivo.Length > 0)
            {
                string carpeta = "gpuestoAdd";
                string nombreArchivo = $"Estudio_{id_gestionpuesto}_{Path.GetFileName(archivo.FileName)}";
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

                gpuesto.documento = nombreArchivo;
                await _repositoriogpuestos.ModificarAsync(gpuesto);
            }

            return RedirectToAction("Details", new { id_gestionpuesto });
        }

        private async Task LlenarViewBags()
        {
            var departamentos = await _repositorioDepartamentos.ObtenerDepartamentos();
            var puestosCat = await _repositorioc_Puesto.ObtenerPuestos();

            ViewBag.Departamentos = departamentos.Select(d => new SelectListItem
            {
                Value = d.idDepartamento.ToString(),
                Text = d.NombreDepartamento
            }).ToList();

            ViewBag.CatPuestos = puestosCat.Select(p => new SelectListItem
            {
                Value = p.id_puesto.ToString(),
                Text = p.nom_puesto
            }).ToList();
        }

    }
}
