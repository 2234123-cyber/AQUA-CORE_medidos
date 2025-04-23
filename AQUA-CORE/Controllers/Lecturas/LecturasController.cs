using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.Servicio.Lecturas;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Lecturas
{
    public class LecturasController : Controller
    {
        private readonly IRepositorioLecturas _repositorioLecturas;

        public LecturasController(IRepositorioLecturas repolec)
        {
            _repositorioLecturas = repolec;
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

    }
}
