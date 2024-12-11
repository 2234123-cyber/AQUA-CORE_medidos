using AQUA_CORE.Models;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Models.Comercial;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;
using AQUA_CORE.Servicios.Comercial;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace AQUA_CORE.Controllers.Cobranza
{
    public class CobranzaController : Controller
    {

        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioOtrosCobros _repositorioOtrosCobros;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<UsuarioCore> _userManager;
        private readonly IRepositorioConceptos _repositorioConceptos;
        public CobranzaController(IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService, IRepositorioOtrosCobros repositorioOtrosCobros, IHttpContextAccessor httpContextAccessor, UserManager<UsuarioCore> userManager,
            IRepositorioConceptos repositorioconceptos)
        {
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositorioOtrosCobros = repositorioOtrosCobros;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _repositorioConceptos = repositorioconceptos;
        }


        // GET: CobranzaController
        [HttpGet("Cobranza/Index")]
        public ActionResult Index()
        {
            return View();
        }

        // GET: CobranzaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CobranzaController/Create
        [HttpPost]
        
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CobranzaController/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int IDUsuario)
        {
            var cobranza = await _repositorioOtrosCobros.ObtenerDetalleAsync(IDUsuario);

            if (cobranza == null)
            {
                cobranza = new OtrosCobros
                {
                    IDUsuario = IDUsuario
                    // Inicializa otros valores por defecto aquí si es necesario
                };
            }

            ViewBag.IDconcepto = await _repositorioConceptos.ObtenerListado();

            return PartialView(cobranza);

        }

        // POST: ListadoContrato/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, OtrosCobros cobranza)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            UsuarioCore user = await _userManager.FindByIdAsync(userId);
            cobranza.IDUser = user.NombreCompleto;

            // Verifica si el registro ya existe
            var registroExistente = await _repositorioOtrosCobros.ObtenerDetalleAsync(cobranza.IDUsuario);

            if (registroExistente == null)
            {
                // Si no existe, crea uno nuevo
                await _repositorioOtrosCobros.CrearAsync(cobranza);
            }
            else
            {
                // Si existe, actualiza el registro
                await _repositorioOtrosCobros.ModificarAsync(cobranza);
            }

            return RedirectToAction("Index", "ListadoContrato");

            ViewBag.IDconcepto = await _repositorioConceptos.ObtenerListado();
        }

        public async Task<IActionResult> Details(int IDUsuario)
        {

            var cobranza = await _repositorioOtrosCobros.ObtenerDetalleAsync(IDUsuario);
         
            if (cobranza == null)
            {
                return Content("     Sin registros disponibles.");
            }

            ViewBag.IDconcepto = await _repositorioConceptos.ObtenerListado();
            return PartialView(cobranza);
        }

        // GET: CobranzaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CobranzaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
