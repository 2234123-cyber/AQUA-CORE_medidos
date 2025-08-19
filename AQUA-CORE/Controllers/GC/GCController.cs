using AQUA_CORE.Models;
using AQUA_CORE.Models.GC;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.GC;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;


using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.GC
{
    public class GCController : Controller
    {
        private readonly IRepositorioGC _repositorioCorrespondencia;
        private readonly IRepositorioDepartamentos _repositorioDepartamento;
        private readonly IRepositorioEstados _repositorioestados;
        private readonly IRepositorioTipoCorrespondencia _repositorioTPC;
        private readonly IRepositorioTB _repositoriTB;
        private readonly IRepositorioEstadoCorrespondecia _repositorioEstadoCorrespondecia;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;

        public GCController(IRepositorioGC repositorioCorrespondencia, IRepositorioDepartamentos repositorioDepartamento, IRepositorioEstados repositorioEstados, IRepositorioTipoCorrespondencia repositorioTPC, IRepositorioTB repositoriTB, IRepositorioEstadoCorrespondecia repositorioEstadoCorrespondecia, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioCorrespondencia = repositorioCorrespondencia;
            _repositorioDepartamento = repositorioDepartamento;
            _repositorioestados = repositorioEstados;
            _repositorioTPC = repositorioTPC;
            _repositoriTB = repositoriTB;
            _repositorioEstadoCorrespondecia = repositorioEstadoCorrespondecia;
            _datosEmpresaService = datosEmpresaService;
        }

        // GET: Correspondencia/Index
        [HttpGet("GC/Index")]
        public async Task<IActionResult> Index(GCFiltroviewModel filtro)
        {
            filtro.TipoBeneficio = await _repositoriTB.ObtenerTipoBeneficioSelectListAsync(filtro.IDBeneficio);
            filtro.TipoDoc = await _repositorioTPC.ObtenerTipoCorrespondenciaSelectListAsync(filtro.IDTipoDocto);
            filtro.Estado = await _repositorioEstadoCorrespondecia.ObtenerEstadoSelectListAsync(filtro.IDEstado);
            filtro.Departamentos = await _repositorioDepartamento.ObtenerDepartamentosSelectListAsync(filtro.idDepartamento);

            filtro.Estatus = new List<SelectListItem>
    {
        new("Aceptado", "Aceptado"),
        new("Cancelado", "Cancelado"),
        new("Pendiente", "Pendiente")
    };

            // Obtener todos los resultados filtrados
            var todas = await _repositorioCorrespondencia.FiltrarCorrespondencia(filtro);

            // Guardar los resultados filtrados en la vista
            ViewBag.ListadoV = todas;
            ViewBag.ListadoV = await _repositorioCorrespondencia.ObtenerListadoV();

            return View(filtro);
        }

        // GET: Correspondencia/Create
        public async Task<IActionResult> Create()
        {
            var TipoDoc = await _repositorioTPC.ObtenerListado();
            ViewBag.TipoDoc = TipoDoc;

            var TB = await _repositoriTB.ObtenerListado();
            ViewBag.TB = TB;

            var ec = await _repositorioEstadoCorrespondecia.ObtenerListado();
            ViewBag.ec = ec;

            var d = await _repositorioDepartamento.ObtenerListado();
            ViewBag.d = d;

         
            return View();
        }


        // POST: Correspondencia/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Correspondencia GC, IFormFile Documento)
        {
            GC.Status = "Activo";

            try
            {
                if (Documento != null && Documento.Length > 0)
                {
                  
                    string nombreArchivo = Path.GetFileName(Documento.FileName);
                    string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "DocumentosCorrespondencia");

                    if (!Directory.Exists(rutaCarpeta))
                    {
                        Directory.CreateDirectory(rutaCarpeta);
                    }

                    string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await Documento.CopyToAsync(stream);
                    }

                    GC.Documento = nombreArchivo;
                    GC.Ruta = $"/DocumentosCorrespondencia/{nombreArchivo}"; // Ruta relativa
                }


                await _repositorioCorrespondencia.CrearAsync(GC);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la correspondencia: {ex.Message}");

                ViewBag.TipoDoc = await _repositorioTPC.ObtenerListado();
                ViewBag.TB = await _repositoriTB.ObtenerListado();
                ViewBag.ec = await _repositorioEstadoCorrespondecia.ObtenerListado();
                ViewBag.d = await _repositorioDepartamento.ObtenerListado();

                // NUEVO: volver a cargar listado si hay error
                ViewBag.ListadoCorrespondencia = await _repositorioCorrespondencia.ObtenerListadoV();

                return View(GC);
            }

        }

        



        public async Task<IActionResult> Details(int id)
        {
            // Obtener el detalle de la correspondencia usando el repositorio
            var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
            if (correspondencia == null)
            {
                // Si no se encuentra la correspondencia, retornar NotFound
                return NotFound();
            }

            // Obtener la lista de departamentos para mostrar el nombre del departamento
            var departamentos = await _repositorioDepartamento.ObtenerListado();
            ViewBag.departamento = departamentos;

            // Retornar la vista pasando el modelo de correspondencia
            return View(correspondencia);
        }


        // GET: Correspondencia/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
            if (correspondencia == null)
            {
                return NotFound();
            }
            return View(correspondencia);
        }

       
        // POST: Correspondencia/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Correspondencia correspondencia)
        {
            try
            {
                if (id != correspondencia.ID)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioCorrespondencia.ModificarAsync(correspondencia);
                    return RedirectToAction(nameof(Index));
                }
                return View(correspondencia);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar la correspondencia: {ex.Message}");
                return View(correspondencia);
            }
        }

        // GET: Correspondencia/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
            if (correspondencia == null)
            {
                return NotFound();
            }
            return View(correspondencia);
        }

        // POST: Correspondencia/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await _repositorioCorrespondencia.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar la correspondencia: {ex.Message}");
                return View();
            }
        }

        // GET: GC/AgregarSeguimiento/5
        public async Task<IActionResult> AgregarSeguimiento(int id)
        {
            ViewBag.IDCorrespondencia = id;
            return View(new SeguimientoCorrespondencia { IDCorrespondencia = id, FechaSeguimiento = DateTime.Now });
        }

        public IRepositorioDepartamentos Get_repositorioDepartamento()
        {
            return _repositorioDepartamento;
        }

        public async Task<IActionResult> Turnar(int id, List<int> areasSeleccionadas)
        {
            if (areasSeleccionadas == null || areasSeleccionadas.Count == 0)
            {
                ModelState.AddModelError("", "Debe seleccionar al menos un área.");
                var departamentos = await _repositorioDepartamento.ObtenerListado();
                ViewBag.Departamentos = departamentos;
                return View(await _repositorioCorrespondencia.ObtenerDetalleAsync(id));
            }

            try
            {
                foreach (var areaId in areasSeleccionadas)
                {
                    var seguimiento = new SeguimientoCorrespondencia
                    {
                        IDCorrespondencia = id,
                        TipoCorrespondencia = "Turno a otra área",
                        FechaSeguimiento = DateTime.Now,
                        UsuarioResponsable = User.Identity?.Name ?? "Sistema",
                        Observaciones = "Turno a área: " + areaId,
                        AccionesTomadas = "Turno a área: " + areaId,
                        IDEstado = 1
                    };

                    await _repositorioCorrespondencia.CrearSeguimientoAsync(seguimiento);
                }

                var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
                correspondencia.Status = "Enviado a áreas";
                await _repositorioCorrespondencia.ModificarAsync(correspondencia);

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al turnar el oficio: {ex.Message}");
                var CDepartamentos = await _repositorioDepartamento.ObtenerListado();
                ViewBag.Departamentos = new SelectList(CDepartamentos, "idDepartamento", "NombreDepartamento");

                return View(await _repositorioCorrespondencia.ObtenerDetalleAsync(id));
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTiposPorClasificacion(string clasificacion)
        {
            string inicial = clasificacion switch
            {
                "Interna" => "I",
                "Externa" => "E",
                "Apoyo" => "A",
                "Tarjeta informativa" => "A",
                _ => ""
            };

            if (string.IsNullOrEmpty(inicial))
                return Json(new List<object>());

            var tipos = await _repositorioTPC.ObtenerPorInicialProcedenciaAsync(inicial);

            return Json(tipos.Select(x => new
            {
                value = x.IDTipoDocto,
                text = x.Descripcion
            }));
        }

       [HttpGet("ImprimirExcel")]
public async Task<IActionResult> ImprimirExcel()
{
    try
    {
        // Obtener el nombre de la empresa
        var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
        var nombreEmpresa = datosEmpresa?.NombreEmpresa ?? "Empresa Desconocida";

        // Obtener los datos de correspondencia desde el repositorio correspondiente
        var correspondencia = await _repositorioCorrespondencia.ObtenerCorrespondenciaAsync(); // <-- Este método debe existir

        if (correspondencia == null || !correspondencia.Any())
        {
            return BadRequest("No hay datos de correspondencia para exportar.");
        }

        // Generar el archivo Excel
        var excelStream = await _repositorioCorrespondencia.GenerarCatalogoVacacionesExcelAsync(correspondencia, nombreEmpresa);

        return File(
            excelStream,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"correspondencia_{DateTime.Now:yyyyMMdd}.xlsx"
        );
    }
    catch (Exception ex)
    {
        ViewBag.ErrorMessage = $"Error al generar el archivo Excel: {ex.Message}";
        return View("Error");
    }
}



    }
}
