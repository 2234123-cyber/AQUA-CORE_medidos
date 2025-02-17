using AQUA_CORE.cfdi;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Controllers
{
    public class TipoComprobanteController : Controller
    {
        private readonly IRepositorioTipoComprobante _repositoriotipocomprobante;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public TipoComprobanteController(IRepositorioTipoComprobante repositorioTipoComprobante, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {
            _repositoriotipocomprobante = repositorioTipoComprobante;
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        // GET: Cajas/Index
        public async Task<IActionResult> Index(int? page)
        {
            var Tipo = await _repositoriotipocomprobante.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedTipo = Tipo
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(Tipo.Count() / (double)pageSize);

            return View(pagedTipo);
        }

        // GET: Cajas/Create
        public async Task<IActionResult> Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CTipocomprobante tipo)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositoriotipocomprobante.CrearAsync(tipo);
                    return RedirectToAction(nameof(Index));
                }
                return View(tipo);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la Folio: {ex.Message}");
                return View(tipo);
            }
        }

        // GET: Cajas/Edit/5
        // GET: CajasController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Console.WriteLine("ID recibido: " + id);  // Verifica el valor de id
            var banco = await _repositoriotipocomprobante.ObtenerDetalleAsync(id);
            if (banco == null)
            {
                return NotFound();
            }
            return View(banco);
        }



        // POST: CajasController/Edit/5
        [HttpPost]

        public async Task<IActionResult> Edit(int id, CTipocomprobante elemento)
        {

            if (id != elemento.IdtipoComprobante)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(elemento);
            }

            try
            {
                await _repositoriotipocomprobante.ModificarAsync(elemento);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar el comprobante {ex.Message}";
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

            var ccomprobante = await _repositoriotipocomprobante.ObtenerDetalleAsync(id);

            if (ccomprobante == null)
            {
                return NotFound();
            }

            return View(ccomprobante);
        }


        // GET: DescuentosController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var Comprobante = await _repositoriotipocomprobante.ObtenerDetalleAsync(id);
            if (Comprobante == null)
            {
                return NotFound();
            }
            return View(Comprobante);
        }

        // POST: Cajas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var Comprobante = await _repositoriotipocomprobante.ObtenerDetalleAsync(id);
                if (Comprobante == null)
                {
                    return NotFound();
                }

                await _repositoriotipocomprobante.EliminarAsync(id);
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
