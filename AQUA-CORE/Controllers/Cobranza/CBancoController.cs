using AQUA_CORE.Controllers.ordenes;
using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Controllers
{
    public class CBancoController : Controller
    {
        private readonly IRepositorioCBanco _repositorioCBanco;

        public CBancoController(IRepositorioCBanco repositorioCBanco)
        {
            _repositorioCBanco = repositorioCBanco;
        }

        // GET: Cajas/Index
        public async Task<IActionResult> Index(int? page)
        {
            var Banco = await _repositorioCBanco.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedBanco = Banco
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(Banco.Count() / (double)pageSize);

            return View(pagedBanco);
        }

        // GET: Cajas/Create
        public async Task<IActionResult> Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CBanco Banco)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioCBanco.CrearAsync(Banco);
                    return RedirectToAction(nameof(Index));
                }
                return View(Banco);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Folio: {ex.Message}");
                return View(Banco);
            }
        }

        // GET: Cajas/Edit/5
        // GET: CajasController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Console.WriteLine("ID recibido: " + id);  // Verifica el valor de id
            var banco = await _repositorioCBanco.ObtenerDetalleAsync(id);
            if (banco == null)
            {
                return NotFound();
            }
            return View(banco);
        }



        // POST: CajasController/Edit/5
        [HttpPost]

        public async Task<IActionResult> Edit(int id, CBanco elemento)
        {

            if (id != elemento.Idbanco)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(elemento);
            }

            try
            {
                await _repositorioCBanco.ModificarAsync(elemento);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar la c_estadosordenes {ex.Message}";
                return View(elemento);
            }
        }



        // GET: MCalle/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {      
                return NotFound();
            }

            var CBanco = await _repositorioCBanco.ObtenerDetalleAsync(id);

            if (CBanco == null)
            {
                return NotFound();
            }

            return View(CBanco);
        }


        // GET: DescuentosController/Delete/5
        public async Task<IActionResult> Deleted(int id)
        {
            var banco = await _repositorioCBanco.ObtenerDetalleAsync(id);
            if (banco == null)
            {
                return NotFound();
            }
            return View(banco);
        }

        // POST: Cajas/Delete/5
        [HttpPost, ActionName("Deleted")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var banco = await _repositorioCBanco.ObtenerDetalleAsync(id);
                if (banco == null)
                {
                    return NotFound();
                }

                await _repositorioCBanco.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el Banco: {ex.Message}";
                return View("Error");
            }
        }
    }
}
