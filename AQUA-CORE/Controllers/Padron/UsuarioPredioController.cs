using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Controllers.Padron
{
    public class UsuarioPredioController : Controller
    {

        private readonly IRepositorioUsuarioPredio _repositorioUsuarioPredio;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioEstadopredio _repositorioestadopredio;

        public UsuarioPredioController(IRepositorioUsuarioPredio repositorioUsuarioPredio, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService, IRepositorioEstadopredio repositorioestadopredio)
        {
            _repositorioUsuarioPredio = repositorioUsuarioPredio;
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositorioestadopredio = repositorioestadopredio;
        }

        // GET: UsuarioPredioController
        public ActionResult Index()
        {
            return View();
        }

        // GET: UsuarioPredioController/Details/5
        public async Task<IActionResult> Details(int IDUsuario)
        {
            var predio = await _repositorioUsuarioPredio.ObtenerPorIDUsuarioAsync(IDUsuario);
            // Carga el listado de estados para la vista, si es necesario
            ViewBag.id_EstadoPredio = await _repositorioestadopredio.ObtenerListado();

            if (predio == null)
            {
                return Content("     Sin registros disponibles.");
            }
            return PartialView(predio);
        }

        // GET: UsuarioPredioController/Create
        [HttpGet]
        public async Task<IActionResult> Create(int IDUsuario)
        {
            usuariopredio usuario = new usuariopredio();
            usuario.IDUsuario = IDUsuario;

         var predio =   await _repositorioestadopredio.ObtenerListado();
            ViewBag.id_EstadoPredio = predio;

            return View(usuario);
        }

        // POST: UsuarioPredioController/Create
        [HttpPost]
        public async Task<IActionResult> Create(usuariopredio usuario)
        {
            
            await _repositorioUsuarioPredio.CrearAsync(usuario);
                return RedirectToAction(nameof(Index));
            
        }

        public async Task<IActionResult> Edit(int IDUsuario)
        {
            // Intenta obtener el registro existente en la base de datos
            var predio = await _repositorioUsuarioPredio.ObtenerPorIDUsuarioAsync(IDUsuario);

            // Si no existe el registro, crea uno nuevo con el IDUsuario establecido
            if (predio == null)
            {
                predio = new usuariopredio
                {
                    IDUsuario = IDUsuario
                    // Inicializa otros valores por defecto aquí si es necesario
                };
            }

            // Carga el listado de estados para la vista, si es necesario
            ViewBag.id_EstadoPredio = await _repositorioestadopredio.ObtenerListado();
            return PartialView(predio);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int IDUsuario, usuariopredio predio)
        {
            if (ModelState.IsValid)
            {
                // Verifica si el registro ya existe
                var registroExistente = await _repositorioUsuarioPredio.ObtenerPorIDUsuarioAsync(predio.IDUsuario);

                if (registroExistente == null)
                {
                    // Si no existe, crea uno nuevo
                    await _repositorioUsuarioPredio.CrearAsync(predio);
                }
                else
                {
                    // Si existe, actualiza el registro
                    await _repositorioUsuarioPredio.ModificarAsync(predio);
                }

                return RedirectToAction("Index", "ListadoContrato");
            }

            // Si el modelo no es válido, vuelve a cargar los datos necesarios para la vista
            ViewBag.id_EstadoPredio = await _repositorioestadopredio.ObtenerListado();
            return View(predio);
        }


    }

    //// GET: UsuarioPredioController/Delete/5
    //public ActionResult Delete(int id)
    //{
    //    return View();
    //}

    //// POST: UsuarioPredioController/Delete/5
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public ActionResult Delete(int id, IFormCollection collection)
    //{
    //    try
    //    {
    //        return RedirectToAction(nameof(Index));
    //    }
    //    catch
    //    {
    //        return View();
    //    }
    //}
}

