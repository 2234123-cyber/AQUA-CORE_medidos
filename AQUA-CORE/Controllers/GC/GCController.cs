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

        public GCController(IRepositorioGC repositorioCorrespondencia, IRepositorioDepartamentos repositorioDepartamento, IRepositorioEstados repositorioEstados, IRepositorioTipoCorrespondencia repositorioTPC, IRepositorioTB repositoriTB, IRepositorioEstadoCorrespondecia repositorioEstadoCorrespondecia)
        {
            _repositorioCorrespondencia = repositorioCorrespondencia;
            _repositorioDepartamento = repositorioDepartamento;
            _repositorioestados = repositorioEstados;
            _repositorioTPC = repositorioTPC;
            _repositoriTB = repositoriTB;
            _repositorioEstadoCorrespondecia = repositorioEstadoCorrespondecia;
        }

        // GET: Correspondencia/Index
        [HttpGet("GC/Index")]
        public async Task<IActionResult> Index(GCFiltroviewModel filtro)
        {
           
          
            filtro.Departamentos = await _repositorioDepartamento.ObtenerDepartamentosSelectListAsync(filtro.id_departamento);
            filtro.TipoBeneficio = await _repositoriTB.ObtenerTipoBeneficioSelectListAsync(filtro.IDBeneficio);
            filtro.TipoDoc = await _repositorioTPC.ObtenerTipoCorrespondenciaSelectListAsync(filtro.IDTipoDocto);
            filtro.Estado = await _repositorioEstadoCorrespondecia.ObtenerEstadoSelectListAsync(filtro.IDEstado);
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

            var TipoDoc = await _repositorioTPC.ObtenerListado();
            ViewBag.TipoDoc = TipoDoc;
            var TB = await _repositoriTB.ObtenerListado();
            ViewBag.TB = TB;

            var ec = await _repositorioEstadoCorrespondecia.ObtenerListado();
            ViewBag.ec = ec;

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

            var TipoDocumento = await _repositorioTPC.ObtenerListado();
            ViewBag.TipoDocumento = TipoDocumento;

            var TB = await _repositoriTB.ObtenerListado();
            ViewBag.TB = TB;

            var ec = await _repositorioEstadoCorrespondecia.ObtenerListado();
            ViewBag.ec = ec;


            await _repositorioCorrespondencia.CrearAsync(GC); // Aquí se debería usar el repositorio adecuado para crear la orden
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Details(int id)
        {
            var correspondencia = await _repositorioCorrespondencia.ObtenerDetalleAsync(id);
            if (correspondencia == null)
            {
                return NotFound();
            }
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
    }
}
