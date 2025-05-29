using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.ViewModels.Facturacion;
using AQUA_CORE.Servicio.Lecturas;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;
using AQUA_CORE.ViewsModels;
using AQUA_CORE.ViewsModels.Facturacion;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.Lecturas
{
    public class LecturasController : Controller
    {
        private readonly IRepositorioLecturas _repositorioLecturas;
        private readonly IRepositorioLecturistas _repositoriolecturistas;
        private readonly IRepositorioRegion _repositorioRegiones;
        private readonly IRepositorioRutas _repositorioRutas;
        private readonly IRepositorioUsuario _repositorioUsuarios;

        public LecturasController(
            IRepositorioLecturas repolec,
            IRepositorioLecturistas repositoriolecturistas,
            IRepositorioRegion repositorioRegiones,
            IRepositorioRutas repositorioRutas,
            IRepositorioUsuario repositorioUsuarios)
        {
            _repositorioLecturas = repolec;
            _repositoriolecturistas = repositoriolecturistas;
            _repositorioRegiones = repositorioRegiones;
            _repositorioRutas = repositorioRutas;
            _repositorioUsuarios = repositorioUsuarios;
        }

        public async Task<IActionResult> ListarLecturas(int id)
        {
            var cuenta = await _repositorioLecturas.ObtenerCuentaActualAsync(id);

            if (cuenta == null)
                return NotFound("Cuenta no encontrada.");

            var lecturas = await _repositorioLecturas.ObtenerListado(cuenta.Value);
            return View(lecturas);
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

        [HttpGet]
        public async Task<IActionResult> FormularioLecturasMasivasAsync()
        {
            ViewBag.Lecturistas = await _repositoriolecturistas.ObtenerListado();
            return View();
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
                lectura.IdLecturista = idlecturista;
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

        
        public async Task<IActionResult> IndexLectura()
        {
            // Cargar las regiones en la vista inicial
            ViewBag.Regiones = await _repositorioRegiones.ObtenerListado();

            // Inicializar Rutas como lista vacía solo si no se selecciona una región
            ViewBag.Rutas = new List<Rutas>(); 

            // También podrías agregar un valor para indicar que no se ha seleccionado aún ninguna región
            ViewBag.SelectedRegion = null;
            ViewBag.SelectedRuta = null;

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> IndexLectura(string IDRegion, int IDRuta)
        {
            // Cargar las regiones siempre
            ViewBag.Regiones = await _repositorioRegiones.ObtenerListado();

            // Obtener las rutas de la región seleccionada
            ViewBag.Rutas = await _repositorioRutas.ObtenerRutaPorRegionAsync(IDRegion);

            // Obtener usuarios para la región y ruta seleccionadas
            var usuarios = await _repositorioUsuarios.ObtenerUsuariosPorRegionYRutaAsync(IDRegion, IDRuta);
            ViewBag.Resultado = usuarios;

            return View();
        }


    }
}
