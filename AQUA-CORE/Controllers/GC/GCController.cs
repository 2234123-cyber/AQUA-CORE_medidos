using AQUA_CORE.Models;
using AQUA_CORE.Models.GC;
using AQUA_CORE.Servicios;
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

        public GCController(IRepositorioGC repositorioCorrespondencia, IRepositorioDepartamentos repositorioDepartamento)
        {
            _repositorioCorrespondencia = repositorioCorrespondencia;
            _repositorioDepartamento = repositorioDepartamento;

        }

        // GET: Correspondencia/Index
        [HttpGet("GC/Index")]
        public async Task<IActionResult> Index(GCFiltroviewModel filtro)
        {
           
          
                filtro.Departamentos = await _repositorioDepartamento.ObtenerDepartamentosSelectListAsync(filtro.id_departamento);
               
                filtro.Estatus = new List<SelectListItem>
    {
        new("Aceptado", "Aceptado"),
        new("Cancelado", "Cancelado"),
        new("Pendiente", "Pendiente")
    };

                var todas = await _repositorioCorrespondencia.FiltrarCorrespondencia(filtro);

                int totalRegistros = todas.Count();
                filtro.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / filtro.RegistrosPorPagina);

                filtro.Correspondencia = todas
                    .Skip((filtro.PaginaActual - 1) * filtro.RegistrosPorPagina)
                    .Take(filtro.RegistrosPorPagina);

                return View(filtro);
            }

        // GET: Correspondencia/Create
        public async Task<IActionResult> Create()
        {

            var departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.departamento = departamento;

            return View();
        }

        // POST: Correspondencia/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Correspondencia GC)
        {
            GC.Status = "Activo";

            var departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.departamento = departamento;

            await _repositorioCorrespondencia.CrearAsync(GC); // Aquí se debería usar el repositorio adecuado para crear la orden
            return RedirectToAction("Index");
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




    }
}
