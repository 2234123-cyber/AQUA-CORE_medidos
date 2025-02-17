using AQUA_CORE.Controllers.ordenes;
using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Cfdi;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using iText.Kernel.Pdf;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Controllers
{
    public class TipoRelacionController : Controller
    {
        private readonly IRepositorioTipoRelacion _repositorioTipoRelacion;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;



        public TipoRelacionController(IRepositorioTipoRelacion repositorioTipoRelacion, IPdfServicioCatalogo Repositoriocatalogo, IRespositorioDatosEmpresa repoempresa)
        {
            _repositorioTipoRelacion = repositorioTipoRelacion;
            _pdfService = Repositoriocatalogo;
            _datosEmpresaService = repoempresa;

        }

        // GET: Cajas/Index
        public async Task<IActionResult> Index(int? page)
        {
            var tipo = await _repositorioTipoRelacion.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedtipo = tipo
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(tipo.Count() / (double)pageSize);

            return View(pagedtipo);
        }

        // GET: Cajas/Create
        public async Task<IActionResult> Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CTiporelacion Relacion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioTipoRelacion.CrearAsync(Relacion);
                    return RedirectToAction(nameof(Index));
                }
                return View(Relacion);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Folio: {ex.Message}");
                return View(Relacion);
            }
        }

        // GET: Cajas/Edit/5
        // GET: CajasController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Console.WriteLine("ID recibido: " + id);  // Verifica el valor de id
            var relacion = await _repositorioTipoRelacion.ObtenerDetalleAsync(id);
            if (relacion == null)
            {
                return NotFound();
            }
            return View(relacion);
        }



        // POST: CajasController/Edit/5
        [HttpPost]

        public async Task<IActionResult> Edit(int id, CTiporelacion elemento)
        {

            if (id != elemento.IdtipoRelacion)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(elemento);
            }

            try
            {
                await _repositorioTipoRelacion.ModificarAsync(elemento);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar la c_tiporelacion {ex.Message}";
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

            var CBanco = await _repositorioTipoRelacion.ObtenerDetalleAsync(id);

            if (CBanco == null)
            {
                return NotFound();
            }

            return View(CBanco);
        }


        // GET: DescuentosController/Delete/5
        public async Task<IActionResult> Deleted(int id)
        {
            var relacion = await _repositorioTipoRelacion.ObtenerDetalleAsync(id);
            if (relacion == null)
            {
                return NotFound();
            }
            return View(relacion);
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
                var banco = await _repositorioTipoRelacion.ObtenerDetalleAsync(id);
                if (banco == null)
                {
                    return NotFound();
                }

                await _repositorioTipoRelacion.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el Tipo Relacion: {ex.Message}";
                return View("Error");
            }
        }




    }
}
