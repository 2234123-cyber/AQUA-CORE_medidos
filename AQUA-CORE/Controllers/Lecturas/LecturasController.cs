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
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;


namespace AQUA_CORE.Controllers.Lecturas
{
    public class LecturasController : Controller
    {
        private readonly IRepositorioLecturas _repositorioLecturas;
        private readonly IRepositorioLecturistas _repositoriolecturistas;
        private readonly IRepositorioRegion _repositorioRegion;
        private readonly IRepositorioRutas repositorioRutas;
        private readonly IRepositorioUsuario _repositoriousuarios;
        private readonly IRepositorioSituacion _repositorioSituacion;

        public LecturasController(IRepositorioLecturas repolec, IRepositorioLecturistas repositoriolecturistas, IRepositorioRegion repositorioRegion, IRepositorioRutas repositorioRutas, IRepositorioUsuario repositoriousuarios
             ,IRepositorioSituacion repositorioSitacion)
        {
            _repositorioLecturas = repolec;
            _repositoriolecturistas = repositoriolecturistas;
            this._repositorioRegion = repositorioRegion;
            this.repositorioRutas = repositorioRutas;
            _repositoriousuarios = repositoriousuarios;
            _repositorioSituacion = repositorioSitacion;
        }

        public async Task<IActionResult> ListarLecturas(int cuenta)
        {
            var lecturas = await _repositorioLecturas.ObtenerPorCuenta(cuenta);

            if (lecturas == null || !lecturas.Any())
                lecturas = new List<lecturas>();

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



        [HttpGet]
        public async Task<IActionResult> EditarLecturasMasivas(
            FiltroLecturasMasivasViewModel modelo,
            int page = 1)   // Por defecto, página 1
        {
            const int pageSize = 50;

            // 1) Obtén todas las lecturas según el filtro
            var todasLecturas = await _repositorioLecturas
                .ObtenerLecturasPorPeriodoAsync(
                    modelo.Mes,
                    modelo.Anio,
                    modelo.Region,
                    modelo.Ruta);

            // 2) Cuenta cuántas lecturas hay en total
            int totalCount = todasLecturas.Count();

            // 3) Usa Skip/Take para quedarte solo con la “página” solicitada
            var lecturasPagina = todasLecturas
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // 4) Obtén las listas de situaciones de manera asíncrona
            var situacionesPadron = await _repositorioSituacion.ObtenerListado("Padrón");
            var situacionesHidrometro = await _repositorioSituacion.ObtenerListado("Hidrómetro");
            var situacionesMedicion = await _repositorioSituacion.ObtenerListado("Medición");

            // 5) Llena el ViewModel con todos los datos
            var modelo2 = new LecturasMasivasInputViewModel
            {
                Filtro = modelo,

                // Paginación:
                TotalItems = totalCount,
                Page = page,
                PageSize = pageSize,
                Lecturas = lecturasPagina,

                // Listas para dropdowns:
                SituacionesPadron = situacionesPadron.ToList(),
                SituacionesHidrometro = situacionesHidrometro.ToList(),
                SituacionesMedicion = situacionesMedicion.ToList()
            };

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
            return RedirectToAction("EditarLecturasMasivas", new
            {
                modelo.Filtro.Mes,
                modelo.Filtro.Anio,
                modelo.Filtro.Region,
                modelo.Filtro.Ruta,
                modelo.Filtro.IdLecturista,
                page = modelo.Page
            });
        }


        [HttpPost]
        public async Task<IActionResult> FormularioLecturasMasivas(FiltroLecturasMasivasViewModel modelo)
        {

            _repositorioLecturas.GenerarLecturasMasivasAsync(modelo);
            return RedirectToAction("EditarLecturasMasivas", modelo); // Mostrará un formulario con dropdowns para región, ruta, mes, año
        }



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

        [HttpGet]
        public async Task<IActionResult> ObtenerCuenta(int cuenta)
        {
            var lecturas = await _repositorioLecturas.ObtenerPorCuenta(cuenta);

            if (lecturas == null || !lecturas.Any())
                lecturas = new List<lecturas>();

            return View(lecturas);
        }


    }



}
