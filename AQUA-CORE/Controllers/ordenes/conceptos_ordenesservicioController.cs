using AQUA_CORE.Models.caja;
using AQUA_CORE.Controllers;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Models.ordenes;
using AQUA_CORE.Models.Administracion;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AQUA_CORE.Controllers.ordenes
{
    public class conceptos_ordenesserviciocontroller : Controller
    {
        private readonly IRepositorioConceptos_ordenesservicio _repositorioConceptos;
        private readonly IRepositorioDepartamentos _repositorioDepartamentos;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioDepartamentos _repositoridepartamentos;
        private readonly IRepositorioc_direccion _repositorioc_direccion;
        private readonly UserManager<UsuarioCore> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public conceptos_ordenesserviciocontroller(IRepositorioConceptos_ordenesservicio repositorioConceptos, IRepositorioDepartamentos repositorioDepartamentos,
            IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService, IRepositorioDepartamentos repoitorioDepartamentos, IRepositorioc_direccion repositorioc_direccion,
            UserManager<UsuarioCore> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _repositorioConceptos = repositorioConceptos;
            _repositorioDepartamentos = repositorioDepartamentos;
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositoridepartamentos = repoitorioDepartamentos;
            _repositorioc_direccion = repositorioc_direccion;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        // GET: DescuentosController
        [HttpGet("Conceptos_ordenesservicio/Index")]
        public async Task<IActionResult> Index(string? searchstring)
        {
            ViewBag.searchstring = searchstring;
            if (searchstring == null)
            {
              var  conceptos = await _repositorioConceptos.ObtenerListado();
                return View(conceptos);
            }
            else
            {
               var conceptos = await _repositorioConceptos.ObtenerListadoxconcepto(searchstring);
                return View(conceptos);
            }

            
        }

        // GET: DescuentosController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var concepto = await _repositorioConceptos.ObtenerDetalleAsync(id);
            if (concepto == null)
            {
                return NotFound();
            }
            return View(concepto);
        }

        public async Task<IActionResult> Detaills(int IDUsuario)
        {

            var cobranza = await _repositorioConceptos.ObtenerDetalleAsync(IDUsuario);

            if (cobranza == null)
            {
                return Content("     Sin registros disponibles.");
            }

            ViewBag.IDconcepto = await _repositorioConceptos.ObtenerListado();
            return PartialView(cobranza);
        }

        // GET: DescuentosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DescuentosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(conceptos_ordenesservicio concepto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _repositorioConceptos.CrearAsync(concepto);
                    return RedirectToAction(nameof(Index));
                }
                return View(concepto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el descuento: {ex.Message}");
                return View(concepto);
            }
        }

        // GET: DescuentosController/Edit/5
        public async Task<IActionResult> Edit(int ID)
        {
            var descuento = await _repositorioConceptos.ObtenerDetalleAsync(ID);
            if (descuento == null)
            {
                return NotFound();
            }
            return View(descuento);
        }

        // POST: DescuentosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int ID, conceptos_ordenesservicio concepto)
        {
            try
            {
                if (ID != concepto.ID)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await _repositorioConceptos.ModificarAsync(concepto);
                    return RedirectToAction(nameof(Index));
                }
                return View(concepto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el descuento: {ex.Message}");
                return View(concepto);
            }
        }

        // GET: DescuentosController/Edit/5
        public async Task<IActionResult> Edita(int IDUsuario)
        {
            var descuento = await _repositorioConceptos.ObtenerPorIDUsuarioAsync(IDUsuario);

            if (descuento == null)
            {
                descuento= new conceptos_ordenesservicio
                    {
                    IDUsuario = IDUsuario
                };
            }

            ViewBag.IDDireccion = await _repositorioc_direccion.ObtenerListado();
            ViewBag.IDDepartamento = await _repositoridepartamentos.ObtenerListado();

            return PartialView(descuento);
        }

        // POST: DescuentosController/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edita(int ID, conceptos_ordenesservicio concepto)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            UsuarioCore user = await _userManager.FindByIdAsync(userId);
            concepto.IDUser = user.NombreCompleto;

            // Verifica si el registro ya existe
            var registroExistente = await _repositorioConceptos.ObtenerPorIDUsuarioAsync(concepto.IDUsuario);

            if (registroExistente == null)
            {
                // Si no existe, crea uno nuevo
                await _repositorioConceptos.CrearAsync(concepto);
            }
            else
            {
                // Si existe, actualiza el registro
                await _repositorioConceptos.ModificarAsync(concepto);
            }

            return RedirectToAction("Index", "ListadoContrato");


            // Si el modelo no es válido, vuelve a cargar los datos necesarios para la vista
            ViewBag.IDDireccion = await _repositorioc_direccion.ObtenerListado();
            ViewBag.IDDepartamento = await _repositoridepartamentos.ObtenerListado();
            return View(concepto);
        }

        // GET: DescuentosController/Delete/5
        public async Task<IActionResult> Delete(int ID)
        {
            var concepto = await _repositorioConceptos.ObtenerDetalleAsync(ID);
            if (concepto == null)
            {
                return NotFound();
            }
            return View(concepto);
        }

        // POST: DescuentosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int ID, IFormCollection collection)
        {
            try
            {
                await _repositorioConceptos.EliminarAsync(ID);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el descuento: {ex.Message}");
                return View();
            }
        }
    }
}
