using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Padron
{

    public class UsuarioMedidorController : Controller
    {

        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioUsuarioMedidor _repositorioUsuarioMedidor;
        private readonly IRepositorioDiametro _repositoriodiametro;
        private readonly IRepositorioUbicacionMedidor _repositorioUbicacionMedidor;
        private readonly IRepositorioMarcaMedidor _repositoriomarcamedidor;

        public UsuarioMedidorController(IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService, IRepositorioUsuarioMedidor repositorioUsuarioMedidor, IRepositorioDiametro repositorioDiametro, IRepositorioUbicacionMedidor repositorioUbicacionMedidor, IRepositorioMarcaMedidor repositoriomarcamedidor)
        
        {
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositorioUsuarioMedidor = repositorioUsuarioMedidor;
            _repositoriodiametro = repositorioDiametro;
            _repositorioUbicacionMedidor = repositorioUbicacionMedidor;
            _repositoriomarcamedidor = repositoriomarcamedidor;
        }
            // GET: UsuarioMedidorController
            public ActionResult Index()
        {
            return View();
        }

        // GET: UsuarioMedidorController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsuarioMedidorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuarioMedidorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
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

        // GET: UsuarioMedidorController/Edit/5
        public async Task<IActionResult> Edit(int IDUsuario)
        {
            // Intenta obtener el registro existente en la base de datos
            var medidor = await _repositorioUsuarioMedidor.ObtenerPorIDUsuarioAsync(IDUsuario);

            // Si no existe el registro, crea uno nuevo con el IDUsuario establecido
            if (medidor == null)
            {
                medidor = new usuariomedidor
                {
                    IDUsuario = IDUsuario
                    // Inicializa otros valores por defecto aquí si es necesario
                };
            }

            // Carga el listado de estados para la vista, si es necesario
            ViewBag.idmarca = await _repositoriomarcamedidor.ObtenerListado();
            ViewBag.id_Diametro = await _repositoriodiametro.ObtenerListado();
            ViewBag.ubmedidor = await _repositorioUbicacionMedidor.ObtenerListado();


            return PartialView(medidor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int IDUsuario, usuariomedidor medidor)
        {
            if (ModelState.IsValid)
            {
                // Verifica si el registro ya existe
                var registroExistente = await _repositorioUsuarioMedidor.ObtenerPorIDUsuarioAsync(medidor.IDUsuario);

                if (registroExistente == null)
                {
                    // Si no existe, crea uno nuevo
                    await _repositorioUsuarioMedidor.CrearAsync(medidor);
                }
                else
                {
                    // Si existe, actualiza el registro
                    await _repositorioUsuarioMedidor.ModificarAsync(medidor);
                }

                return RedirectToAction("Index", "ListadoContrato");
            }

            // Si el modelo no es válido, vuelve a cargar los datos necesarios para la vista
            ViewBag.idmarca = await _repositoriomarcamedidor.ObtenerListado();
            ViewBag.id_Diametro = await _repositoriodiametro.ObtenerListado();
            ViewBag.ubmedidor = await _repositorioUbicacionMedidor.ObtenerListado();
            return View(medidor);
        }

        // GET: UsuarioMedidorController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UsuarioMedidorController/Delete/5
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
