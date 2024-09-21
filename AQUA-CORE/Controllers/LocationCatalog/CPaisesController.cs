using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Servicios;
using iText.Commons.Actions.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace AQUA_CORE.Controllers.LocationCatalog
{
    public class CPaisesController : Controller
    {
        private readonly IRepositorioPaises _Repositoriopaises;

        public CPaisesController(IRepositorioPaises repositoriopaises)
        {
            _Repositoriopaises = repositoriopaises;
        }

        // GET: CPaises
        List<CPaise> listaDeProductos;

        public async Task<IActionResult> Index(int? page)
        {
            var paises = await _Repositoriopaises.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedPaise = paises
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(paises.Count() / (double)pageSize);

            return View(pagedPaise);
        }


        // GET: CPaises/Create
        public async Task<IActionResult> Create()
        {

            return View();
        }
        // POST: CPaises/Create

        [HttpPost]
        public async Task<IActionResult> Create(CPaise CPaise)
        {
            if (!ModelState.IsValid)
            {
                return View(CPaise);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _Repositoriopaises.CrearAsync(CPaise);

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _Repositoriopaises.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CPaise modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.IDPais)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await _Repositoriopaises.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _Repositoriopaises.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }


        //PruebaCarlos

        // GET: CPaises/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _Repositoriopaises.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }

        // POST: CPaises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _Repositoriopaises.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _Repositoriopaises.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }
    }
}
