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

        // GET: CPaises/Details/5
        public async Task<IActionResult> Details(int idPais)
        {
            var pagedPaise = await _Repositoriopaises.ObtenerDetalleAsync(idPais);

            if (pagedPaise == null)
            {
                return NotFound();
            }

            return View(pagedPaise);
        }

        // GET: CPaises/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CPaises/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CPaise CPaise)
        {
            if (ModelState.IsValid)
            {
                await _Repositoriopaises.CrearAsync(CPaise);
                return RedirectToAction(nameof(Index));
            }
            return View(CPaise);
        }

        // POST: CPaises/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // GET: Proveedores/Edit/5
        public async Task<IActionResult> Edit(int idPais)
        {
            var pais = await _Repositoriopaises.ObtenerDetalleAsync(idPais);
            if (pais == null)
            {
                return NotFound();
            }

            return View(pais);
        }

        // POST: Proveedores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int idPais, CPaise paises)
        {
            if (idPais != paises.Idpais)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _Repositoriopaises.ModificarAsync(paises);
                }
                catch (Exception ex)
                {
                    // Manejo de errores
                    ModelState.AddModelError(string.Empty, "Error al actualizar el pais.");
                    Console.WriteLine(ex.Message);
                }
                return RedirectToAction(nameof(Index));
            }

            return View(paises);
        }

        //PruebaCarlos

        // GET: CPaises/Delete/5
        public async Task<IActionResult> Delete(int idPais)
        {
            var paises = await _Repositoriopaises.ObtenerDetalleAsync(idPais);
            if (paises == null)
            {
                return NotFound();
            }

            return View(paises);
        }

        // POST: CPaises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _Repositoriopaises.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
