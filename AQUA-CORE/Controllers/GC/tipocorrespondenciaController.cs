using AQUA_CORE.Models;
using AQUA_CORE.Models.GC;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class TipoCorrespondenciaController : Controller
    {
        private readonly IRepositorioTipoCorrespondencia _repositorio;

        public TipoCorrespondenciaController(IRepositorioTipoCorrespondencia repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var listadoCompleto = await _repositorio.ObtenerListado();

            var paginado = listadoCompleto != null ?
                listadoCompleto.Skip((page - 1) * pageSize).Take(pageSize) : new List<tipocorrespondencia>();

            int totalCount = listadoCompleto != null ? listadoCompleto.Count() : 0;

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.CurrentPage = page;

            return View(paginado);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            // Aquí podrías cargar algún dropdown si fuera necesario
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(tipocorrespondencia modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            try
            {
                await _repositorio.CrearAsync(modelo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear: {ex.Message}");
                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var item = await _repositorio.ObtenerDetalleAsync(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, tipocorrespondencia modelo)
        {
            if (id != modelo.IDTipoDocto)
                return NotFound();

            if (!ModelState.IsValid)
                return View(modelo);

            try
            {
                await _repositorio.ModificarAsync(modelo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar: {ex.Message}");
                return View(modelo);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var item = await _repositorio.ObtenerDetalleAsync(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var item = await _repositorio.ObtenerDetalleAsync(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            try
            {
                await _repositorio.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar: {ex.Message}");
                var item = await _repositorio.ObtenerDetalleAsync(id);
                return View("Eliminar", item);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel()
        {
            try
            {
                var listado = await _repositorio.ObtenerListado();

                // Puedes poner un nombre de empresa fijo o desde algún servicio
                string nombreEmpresa = "Mi Empresa";

                var stream = await _repositorio.GenerarCatalogoExcelAsync(listado, nombreEmpresa);

                return File(stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "TipoCorrespondencia.xlsx");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al exportar Excel: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
