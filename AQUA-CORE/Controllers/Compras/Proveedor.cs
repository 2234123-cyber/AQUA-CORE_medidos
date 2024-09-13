using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Servicios.Compras;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AQUA_CORE.Controllers.Compras
{
    public class ProveedoresController : Controller
    {
        private readonly IRepositorioProveedores _repositorioProveedor;

        public ProveedoresController(IRepositorioProveedores repositorioProveedor)
        {
            _repositorioProveedor = repositorioProveedor;
        }

        // GET: Proveedores
        public async Task<IActionResult> Index(int? page)
        {
            var proveedores = await _repositorioProveedor.ObtenerListadov();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedProveedores = proveedores
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(proveedores.Count() / (double)pageSize);

            return View(pagedProveedores);
        }

        // GET: Proveedores/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // GET: Proveedores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Proveedores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proveedor proveedor)
        {
            if (ModelState.IsValid)
            {
                await _repositorioProveedor.CrearAsync(proveedor);
                return RedirectToAction(nameof(Index));
            }
            return View(proveedor);
        }

        // GET: Proveedores/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // POST: Proveedores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proveedor proveedor)
        {
            if (id != proveedor.IDProveedor)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _repositorioProveedor.ModificarAsync(proveedor);
                }
                catch (Exception ex)
                {
                    // Manejo de errores
                    ModelState.AddModelError(string.Empty, "Error al actualizar el proveedor.");
                    Console.WriteLine(ex.Message);
                }
                return RedirectToAction(nameof(Index));
            }

            return View(proveedor);
        }

        // GET: Proveedores/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // POST: Proveedores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repositorioProveedor.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
