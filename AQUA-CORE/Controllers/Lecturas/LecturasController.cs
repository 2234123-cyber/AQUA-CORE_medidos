using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.ViewModels.Facturacion;
using AQUA_CORE.Servicio.Lecturas;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;


using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models;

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
            // Buscar la cuenta actual con base en cuentaAnterior = id
            var cuenta = await _repositorioLecturas.ObtenerCuentaActualAsync(id);

            if (cuenta == null)
                return NotFound("Cuenta no encontrada.");

            var lecturas = await _repositorioLecturas.ObtenerListado(cuenta.Value);
            return View(lecturas); // Asegúrate de tener la vista correspondiente
        }



        [HttpPost]
        public async Task<IActionResult> GuardarCambiosMasivos(List<lecturas> lecturas)
        {
            foreach (var lectura in lecturas)
            {
                await _repositorioLecturas.ActualizarLecturalleonAsync(lectura);
            }

            if (lecturas.Count > 0)
            {
                return RedirectToAction("ListarLecturas", new { id = lecturas.First().Cuenta });
            }

            return RedirectToAction("ListarLecturas");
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
        public async Task<IActionResult> LecturasMasivas(int Mes, int Anio, int Region, int Ruta, int IdLecturista)
        {
            // Verifica si ya existen lecturas generadas
          

            // Genera las lecturas si no existen
            await _repositorioLecturas.GenerarLecturasMasivasAsync(Mes, Anio, Region, Ruta, IdLecturista);

            // Obtiene el listado completo para editar
            var lecturas = await _repositorioLecturas.ObtenerLecturasPorPeriodoAsync(Mes, Anio, Region, Ruta);

            // Pasar variables necesarias a la vista
            ViewBag.Mes = Mes;
            ViewBag.Anio = Anio;
            ViewBag.Region = Region;
            ViewBag.Ruta = Ruta;
            ViewBag.IdLecturista = IdLecturista;
            ViewBag.Lecturistas = await _repositoriolecturistas.ObtenerListado();

            return View("LecturasMasivasEditable", lecturas);
        }


        [HttpGet]
        public async Task<IActionResult> EditarLecturasMasivas(int mes, int anio, int region, int ruta, int? Idlecturista = null)
        {
            var lecturas = await _repositorioLecturas.ObtenerLecturasPorPeriodoAsync(mes, anio, region, ruta);
            ViewBag.Mes = mes;
            ViewBag.Anio = anio;
            ViewBag.Region = region;
            ViewBag.Ruta = ruta;
            ViewBag.IdLecturista = Idlecturista;
            ViewBag.Lecturistas = await _repositoriolecturistas.ObtenerListado();
            return View(lecturas);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarCambiosMasivos(List<lecturas> lecturas, int mes, int anio, int region, int ruta, int idlecturista)
        {
            foreach (var lectura in lecturas)
            {
                lectura.IdLecturista = idlecturista; // Asignar el lecturista a cada lectura si aplica
                await _repositorioLecturas.ActualizarLecturaAsync(lectura);
            }

            TempData["Mensaje"] = "Cambios guardados correctamente.";
            return RedirectToAction("EditarLecturasMasivas", new { mes, anio, region, ruta, idlecturista });
        }



        [HttpPost]
        public async Task<IActionResult> GuardarCambiosMasivos(List<lecturas> lecturas, int mes, int anio, int region, int ruta)
        {
            foreach (var lectura in lecturas)
            {
                await _repositorioLecturas.ActualizarLecturaAsync(lectura);
            }

            TempData["Mensaje"] = "Cambios guardados correctamente.";
            return RedirectToAction("EditarLecturasMasivas", new { mes, anio, region, ruta });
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


    }












}
