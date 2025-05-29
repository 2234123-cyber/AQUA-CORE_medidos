using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.ViewModels.Facturacion;
using AQUA_CORE.Servicio.Lecturas;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;
using AQUA_CORE.ViewsModels;
using AQUA_CORE.ViewsModels.Facturacion;
using AQUA_CORE.Servicios;

namespace AQUA_CORE.Controllers.Lecturas
{
    public class LecturasController : Controller
    {
        private readonly IRepositorioLecturas _repositorioLecturas;
        private readonly IRepositorioLecturistas _repositoriolecturistas;

        public LecturasController(IRepositorioLecturas repolec, IRepositorioLecturistas repositoriolecturistas)
        {
            _repositorioLecturas = repolec;
            _repositoriolecturistas = repositoriolecturistas;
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



        [HttpGet]
        public async Task<IActionResult> FormularioLecturasMasivasAsync()
        {
            FiltroLecturasMasivasViewModel m= new FiltroLecturasMasivasViewModel();
            ViewBag.Lecturistas = await _repositoriolecturistas.ObtenerListado();

            return View(); // Mostrará un formulario con dropdowns para región, ruta, mes, año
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


    }












}
