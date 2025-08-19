using AQUA_CORE.Helpers;
using AQUA_CORE.Models.Facturacion;
using AQUA_CORE.Servicios.Facturacion;
using AQUA_CORE.ViewModels.Facturacion;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;


namespace AQUA_CORE.Controllers.FacturacionA
{
    public class FacturacionAController : Controller
    {
        private readonly IRepositorioCierreFijo _repositorioCierreFijo;
        private readonly IRepositorioCierres _repositorioCierres;

        public FacturacionAController(
            IRepositorioCierreFijo repositorioCierreFijo,
            IRepositorioCierres repositorioCierres)
        {
            _repositorioCierreFijo = repositorioCierreFijo;
            _repositorioCierres = repositorioCierres;
        }

        public IActionResult Avisos()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Cierre()
        {
            var x = new CierreViewModel();
            var (mes, anio) = await _repositorioCierres.ObtenerSiguienteMesAnioAsync();
            x.Mes = MesHelper.ObtenerAbreviaturaMes(mes); ;
            x.Anio = anio;
            return View(x);
        }


        public IActionResult Verifica()
        {
            return View();
        }

        public IActionResult CiereMedidos()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> EjecutarCierre(string mes, int anio)
        {
            //var errores = await _repositorioCierres.ValidarCierreAsync(mes, anio);

            //if (errores.Any())
            //{
            //    var model = new CierreViewModel
            //    {
            //        Mes = mes,
            //        Anio = anio,
            //        Errores = errores
            //    };

            //    return View("Cierre", model);
            //}


            return RedirectToAction("ProcesarCierre" ,new { mes = mes , anio=anio}); 
        }

        [HttpGet]
        public async Task<IActionResult> ProcesarCierre(string mes, int anio)
        {
            var model = new CierreViewModel
            {
                Mes = mes,
                Anio = anio,
                Errores = new List<string>
                {

                }
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ProcesarCierre(CierreViewModel modelo)
        {
            var resultado = await _repositorioCierreFijo.CierreFijos(modelo.Mes, modelo.Anio);

            if (!resultado)
            {
                modelo.Errores = new List<string> { "No pude hacer el cierre de las cuotas fijas" };
                return View("Cierre", modelo);
            }

            // REDIRECT al GET RegistrarCierre con rutas
            return RedirectToAction("RegistrarCierre", new { mes = modelo.Mes, anio = modelo.Anio });
        }

        [HttpGet]
        public async Task<IActionResult> RegistrarCierre(string mes, int anio)
        {
            // aquí construyes tu VM con los datos (y paso 2 del wizard)
            var vm = new CierreViewModel
            {
                Mes = mes,
                Anio = anio,
                Errores = new List<string>()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarCierre(CierreViewModel modelo)
        {
            try
            {
                await _repositorioCierres.CrearAsync(new CierreMes
                {
                    Mes = modelo.Mes,
                    Anio = modelo.Anio,
                    FechaCierre = DateTime.Now,
                    UsuarioCierre = "sistema",
                    Observaciones = "Cierre inicial automático"
                });

                // guardamos mensaje en TempData y redirigimos al GET ResultadoCierre
            
                return RedirectToAction("ResultadoCierre");
            }
            catch
            {
                // en caso de excepción, volvemos al paso 1
              
                return RedirectToAction("Cierre", new { mes = modelo.Mes, anio = modelo.Anio });
            }
        }

        [HttpGet]
        public IActionResult ResultadoCierre()
        {
            TempData["ResultadoCierre"] = " El cierre de mes se registró correctamente.";
            // aquí solo retornas la vista que mostrará el SweetAlert leyendo TempData
            return View();
        }



    }
}
