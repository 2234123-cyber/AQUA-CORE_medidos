using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios; // Asegúrate de importar el espacio de nombres del servicio
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Controllers.Padron
{
    public class PadronController : Controller
    {
        private readonly IRepositorioVUsuarios _repoVUsuarios;

        public PadronController(IRepositorioVUsuarios repoVUsuarios)
        {
            _repoVUsuarios = repoVUsuarios;
        }

        public IActionResult Index()
        {
            // Obtener listado de usuarios desde el servicio


            // Pasar los datos a la vista
            return View();
        }

        public async Task<IActionResult> Listado()
        {
            // Obtener listado de usuarios desde el servicio
            var usuarios = await _repoVUsuarios.ObtenerListadoAsync();

            // Mapear a ViewModel si es necesario
            var viewModel = usuarios.Select(u => new VUsuario
            {
                Cuenta = u.Cuenta,
                Nombre = u.Nombre,
                Catastral = u.Catastral,
                // Mapea más propiedades según los campos que deseas mostrar en el grid
            });

            return View(viewModel);
        }
    }
}
