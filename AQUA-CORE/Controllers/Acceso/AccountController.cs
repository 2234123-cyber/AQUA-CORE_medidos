using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace AQUA_CORE.Controllers.Acceso
{
    public class AccountController : Controller
    {
        private readonly SignInManager<UsuarioCore> _signInManager;
        private readonly UserManager<UsuarioCore> _userManager;
        private readonly IUsuarioRepository _userRepository;

        public AccountController(UserManager<UsuarioCore> userManager, SignInManager<UsuarioCore> signInManager, IUsuarioRepository userRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userRepository = userRepository;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            model.RememberMe = false;

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.UserName);

                if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
                {
                    var roles = await _userManager.GetRolesAsync(user);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.UserName),
                        new Claim(ClaimTypes.Email, user.Email ?? ""),
                        new Claim("NombreCompleto", user.NombreCompleto ?? "")
                    };

                    foreach (var role in roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }

                    var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);
                    var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                    await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, claimsPrincipal);

                    return RedirectToAction("Menu", "Home");
                }

                ViewBag.Mensaje = "Usuario o contraseña incorrectos";
                return View(model);
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult FalloIdentidad(string mensaje)
        {
            ViewBag.Mensaje = mensaje;
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new UsuarioCore
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    NombreCompleto = model.NombreCompleto,
                    PhoneNumber = model.PhoneNumber
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    var resultRole = await _userRepository.AddUserToRoleAsync(model.UserName, model.Password, "Admin");

                    if (!resultRole.Succeeded)
                    {
                        Console.WriteLine("No se pudo añadir el rol");
                    }

                    return RedirectToAction("Login", "Account");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        public IActionResult RegisterUsuCer(int idcertificador)
        {
            ViewBag.idcertificador = idcertificador;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterUsuCer(RegisterViewModel model)
        {
            ViewBag.Mensaje = "";
            if (ModelState.IsValid)
            {
                var user = new UsuarioCore
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    NombreCompleto = model.NombreCompleto
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    var resultRole = await _userRepository.AddUserToRoleAsync(model.UserName, model.Password, "Certificador");

                    if (!resultRole.Succeeded)
                    {
                        Console.WriteLine("No se pudo añadir el rol");
                    }

                    return RedirectToAction("Login", "Account");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            else
            {
                ViewBag.Mensaje = ModelState.ValidationState;
                return View(model);
            }

            return View(model);
        }
    }
}
