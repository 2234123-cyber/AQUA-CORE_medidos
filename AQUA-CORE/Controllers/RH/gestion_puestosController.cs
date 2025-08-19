using AQUA_CORE.Servicios.RH;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models.rh;

using AQUA_CORE.ViewsModels.RH;
using OfficeOpenXml;
using MySql.Data.MySqlClient;
using System.Data;
using OfficeOpenXml.Style;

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
  
            

            [HttpGet()]
            public async Task<IActionResult> ExportarExcel([FromQuery] DateTime fecha_asignacion)
            {
            var lista = await _repositoriogpuestos.VObtenerListadoFecha(fecha_asignacion);

                using var package = new ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("Gestión de Puestos");

                // Encabezados
                ws.Cells["A1"].Value = "No.";
                ws.Cells["B1"].Value = "No. de Empleado";
                ws.Cells["C1"].Value = "Nombre";
                ws.Cells["D1"].Value = "Departamento";
                ws.Cells["E1"].Value = "Puesto";
                ws.Cells["F1"].Value = "Fecha Asignación";
                ws.Cells["G1"].Value = "Fecha Final";
                ws.Cells["H1"].Value = "Observación";

                using (var range = ws.Cells["A1:H1"])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Contenido
                int row = 2;
                int num = 1;
                foreach (var item in lista)
                {
                    ws.Cells[row, 1].Value = num++;
                    ws.Cells[row, 2].Value = item.num_empleado;
                    ws.Cells[row, 3].Value = item.nombre_completo;
                    ws.Cells[row, 4].Value = item.NombreDepartamento;
                    ws.Cells[row, 5].Value = item.nom_puesto;
                    ws.Cells[row, 6].Value = item.fecha_asignacion.ToString("yyyy-MM-dd");
                    ws.Cells[row, 7].Value = item.fecha_final?.ToString("yyyy-MM-dd") ?? "Laborando";
                    ws.Cells[row, 8].Value = item.observacion;
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();

                var fileName = $"GestionPuestos_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                var content = package.GetAsByteArray();

                return File(content,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            fileName);
            }


        }
}
