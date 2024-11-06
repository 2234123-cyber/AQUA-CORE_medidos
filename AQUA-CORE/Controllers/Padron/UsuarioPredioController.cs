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
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsuarioPredioController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuarioPredioController/Create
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

        // GET: UsuarioPredioController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var predio = await _repositorioUsuarioPredio.ObtenerDetalleAsync(id);

            if (predio == null)
            {
                return NotFound();
            }

              ViewBag.id_EstadoPredio = await _repositorioestadopredio.ObtenerListado();
        
            return View(predio);
        }

        // POST: UsuarioPredioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, usuariopredio predio)
        {
            await _repositorioUsuarioPredio.ModificarAsync(predio);
            return RedirectToAction("Index");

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

