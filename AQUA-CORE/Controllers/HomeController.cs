using AQUA_CORE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

using AQUA_CORE.Models.Administracion;

namespace AQUA_CORE.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<UsuarioCore> _userManager;
        public HomeController(ILogger<HomeController> logger, UserManager<UsuarioCore> userManager)
        {
            _logger = logger;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Menu()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    ViewBag.UserName = user.NombreCompleto; // Asumiendo que tienes esta propiedad
                }
                else
                {
                    _logger.LogWarning("El usuario autenticado no se encontró en UserManager.");
                }
            }
            else
            {
                _logger.LogWarning("El usuario no está autenticado.");
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}