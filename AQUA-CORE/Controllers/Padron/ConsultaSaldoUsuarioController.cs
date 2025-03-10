using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;

namespace AQUA_CORE.Controllers.Padron
{
    public class ConsultaSaldoUsuarioController : Controller
    {
        private readonly IRepositorioUsuario _repositorioVUsuario;
        public ConsultaSaldoUsuarioController(IRepositorioUsuario repoVUsuario)
        {
            _repositorioVUsuario = repoVUsuario;
        }
        public async Task<IActionResult> ConsultaSaldo(int cuenta=0)
        {
            // Obtener listado de usuarios desde el servicio
            var usuarios = await _repositorioVUsuario.ObtenerDetalleCuenta(cuenta);

            // Mapear a ViewModel si es necesario


            return View(usuarios);
        }
    }
}
