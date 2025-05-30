using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.ViewModels.Facturacion;
using AQUA_CORE.Servicio.Lecturas;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;


using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models;
using AQUA_CORE.Helpers;
using Org.BouncyCastle.Asn1.Ocsp;


namespace AQUA_CORE.Controllers.Lecturas
{
    public class LecturasController : Controller
    {
        private readonly IRepositorioLecturas _repositorioLecturas;
        private readonly IRepositorioLecturistas _repositoriolecturistas;
        private readonly IRepositorioRegion _repositorioRegion;
        private readonly IRepositorioRutas repositorioRutas;
        private readonly IRepositorioUsuario _repositoriousuarios;

        public LecturasController(IRepositorioLecturas repolec, IRepositorioLecturistas repositoriolecturistas, IRepositorioRegion repositorioRegion, IRepositorioRutas repositorioRutas, IRepositorioUsuario repositoriousuarios)
        {
            _repositorioLecturas = repolec;
            _repositoriolecturistas = repositoriolecturistas;
            this._repositorioRegion = repositorioRegion;
            this.repositorioRutas = repositorioRutas;
            _repositoriousuarios = repositoriousuarios;
        }

        public async Task<IActionResult> ListarLecturas(int id)
        {
            var cuenta = await _repositorioLecturas.ObtenerCuentaActualAsync(id);

            if (cuenta == null)
                return NotFound("Cuenta no encontrada.");

            var lecturas = await _repositorioLecturas.ObtenerListado(cuenta.Value);
            return View(lecturas);
        }

      

        public async Task<IActionResult> EliminarLectura(int id)
        {
            var lectura = await _repositorioLecturas.ObtenerDetalleAsync(id);

            if (lectura == null)
                return NotFound();

            await _repositorioLecturas.EliminarAsync(id);

            return RedirectToAction("ListarLecturas", new { id = lectura.Cuenta });
        }

        public async Task<IActionResult> FormularioLecturasMasivas()
        {
            var modelo = new FiltroLecturasMasivasViewModel
            {
                Anio = DateTime.Now.Year // ← Establece el año actual por defecto
            };

            // Meses
            ViewBag.Meses = new SelectList(new[]
            {
        new { Value = "1", Text = "Enero" },
        new { Value = "2", Text = "Febrero" },
        new { Value = "3", Text = "Marzo" },
        new { Value = "4", Text = "Abril" },
        new { Value = "5", Text = "Mayo" },
        new { Value = "6", Text = "Junio" },
        new { Value = "7", Text = "Julio" },
        new { Value = "8", Text = "Agosto" },
        new { Value = "9", Text = "Septiembre" },
        new { Value = "10", Text = "Octubre" },
        new { Value = "11", Text = "Noviembre" },
        new { Value = "12", Text = "Diciembre" }
    }, "Value", "Text");

            // Regiones
            var regiones = await _repositorioRegion.ObtenerListado();
            ViewBag.Regiones = regiones.Select(r => new SelectListItem
            {
                Value = r.idregion.ToString(),
                Text = r.Region
            }).ToList();

            // Rutas vacías inicialmente

            ViewBag.Rutas = new List<SelectListItem>();

            // Lecturistas
            var lecturistas = await _repositoriolecturistas.ObtenerListado();
            ViewBag.Lecturistas = lecturistas.Select(l => new SelectListItem
            {
                Value = l.id.ToString(),
                Text = l.NOMBRE
            }).ToList();

            return View("FormularioLecturasMasivas", modelo);
        }


        [HttpPost]
        public async Task<IActionResult> FormularioLecturasMasivas(FiltroLecturasMasivasViewModel modelo)
        {

            _repositorioLecturas.GenerarLecturasMasivasAsync(modelo);
            return RedirectToAction("EditarLecturasMasivas",modelo); // Mostrará un formulario con dropdowns para región, ruta, mes, año
        }


        [HttpGet]
        public async Task<IActionResult> EditarLecturasMasivas(FiltroLecturasMasivasViewModel modelo)
        {

            LecturasMasivasInputViewModel modelo2 = new LecturasMasivasInputViewModel();
            var lecturas = await _repositorioLecturas.ObtenerLecturasPorPeriodoAsync(modelo.Mes, modelo.Anio, modelo.Region, modelo.Ruta);
            modelo2.Lecturas = (List<lecturas>)lecturas;

            modelo2.Filtro = modelo; 
           
            return View(modelo2);
        }

        [HttpPost]
        public async Task<IActionResult> EditarLecturasMasivas(LecturasMasivasInputViewModel modelo)
        {
            foreach (var lectura in modelo.Lecturas)
            {
                lectura.IdLecturista = modelo.Filtro.IdLecturista;
                await _repositorioLecturas.ActualizadeMasivaAsync(lectura);
            }

            TempData["Mensaje"] = "Cambios guardados correctamente.";
            return RedirectToAction("FormularioLecturasMasivas");
        }

        //[HttpPost]
        //public async Task<IActionResult> GuardarCambiosMasivos()
        //{
        //    using var reader = new StreamReader(Request.Body);
        //    var body = await reader.ReadToEndAsync();

        //    Console.WriteLine("JSON recibido:");
        //    Console.WriteLine(body);

        //    return Ok();
        ////}
        //[HttpPost]
        //public IActionResult GuardarCambiosMasivos([FromForm]  IFormCollection form)
        //{
        //    // Solo para depuración: muestra todos los valores recibidos
        //    foreach (var key in form.Keys)
        //    {
        //        Console.WriteLine($"{key} = {form[key]}");
        //    }

        //    // También puedes extraer campos directamente
        //    var mes = form["filtro.mes"];
        //    var anio = form["filtro.anio"];
        //    var region = form["filtro.region"];
        //    var ruta = form["filtro.ruta"];
        //    var idLecturista = form["filtro.idLecturista"];

        //    // Ejemplo de acceso a una lectura individual
        //    var cuentaPrimera = form["Lecturas[0].Cuenta"];
        //    var lecturaActualPrimera = form["Lecturas[0].Lectura_actual"];

        //    TempData["Mensaje"] = "Datos recibidos correctamente.";
        //    return RedirectToAction("EditarLecturasMasivas");
        //}



        public async Task<IActionResult> TomaLectura()
        {
            // Cargar las regiones en la vista inicial
            ViewBag.Regiones = await _repositorioRegion.ObtenerListado();

            // Inicializar Rutas como lista vacía solo si no se selecciona una región
            ViewBag.Rutas = new List<Rutas>();

            // También podrías agregar un valor para indicar que no se ha seleccionado aún ninguna región
            ViewBag.SelectedRegion = null;
            ViewBag.SelectedRuta = null;

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> TomaLectura(string IDRegion, int IDRuta)
        {
            // Cargar las regiones siempre
            ViewBag.Regiones = await _repositorioRegion.ObtenerListado();

            // Obtener las rutas de la región seleccionada


            // Obtener usuarios para la región y ruta seleccionadas
            var usuarios = await _repositoriousuarios.ObtenerUsuariosPorRegionYRutaAsync(IDRegion, IDRuta);
            ViewBag.Resultado = usuarios;

            return View();
        }

    }

   

}
