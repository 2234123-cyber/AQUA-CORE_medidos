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
            var user = await _userManager.FindByNameAsync(model.UserName);
            model.RememberMe = false;
            if (ModelState.IsValid)
            {

                Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    // Redirigir al usuario a la página de inicio después de iniciar sesión correctamente


                    return RedirectToAction("Menu", "Home");
                }
                if (result.IsLockedOut)
                {
                    // Manejar el caso cuando el usuario está bloqueado
                    // Puedes agregar tu lógica aquí
                }
                else
                {
                    // El inicio de sesión falló, mostrar mensaje de error
                    ViewBag.Mensaje = "Usuario o contraseña incorrectos";
                    return View(model);
                }
            }

            // Si llegamos aquí, significa que ocurrió un error de validación, volver a mostrar el formulario con errores
            return View(model);
        }
        public async Task<IActionResult> Logout()
        {
            // Cierra la sesión del usuario
            await _signInManager.SignOutAsync();

            // Limpia las cookies de autenticación del usuario
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

            // Redirige al usuario a la página de inicio
            return RedirectToAction("Index", "Home");
        }
        public IActionResult FalloIdentidad(string mensaje)
        {
            ViewBag.Mensaje = mensaje;
            return View();
        }
        //public async Task<IActionResult> Logout()
        //{
        //    // Cierra la sesión del usuario
        //    await _signInManager.SignOutAsync();

        //    // Limpia las cookies de autenticación del usuario
        //    await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

        //    // Redirige al usuario a la página de inicio
        //    return RedirectToAction("Index", "Home");
        //}


        public IActionResult Register()
        {
            return View();
        }

        // Acción para manejar el formulario de registro
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Crea una instancia del usuario
                var user = new UsuarioCore
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    NombreCompleto = model.NombreCompleto,
                    
                    PhoneNumber = model.PhoneNumber,
                    
                };

                // Intenta crear el usuario
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {

                    var resultrole = await _userRepository.AddUserToRoleAsync(model.UserName, model.Password, "Admin");

                    if (resultrole.Succeeded)
                    {
                        Console.WriteLine("Rol asignado correctamente");
                    }
                    else
                    {
                        Console.WriteLine("No pude añadir el rol ");
                    }

                    // Redirige al usuario a la página de inicio o al inicio de sesión
                    return RedirectToAction("Login", "Account");
                }

                // Agrega errores al modelo si la creación del usuario falla
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Si el modelo no es válido, vuelve a mostrar el formulario con errores
            return View(model);
        }


        public IActionResult RegisterUsuCer(int idcertificador)
        {
            ViewBag.idcertificador = idcertificador;
            return View();
        }

        // Acción para manejar el formulario de registro
        [HttpPost]
        public async Task<IActionResult> RegisterUsuCer(RegisterViewModel model)
        {
            ViewBag.Mensaje = "";
            if (ModelState.IsValid)
            {
                // Crea una instancia del usuario
                var user = new UsuarioCore
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    NombreCompleto = model.NombreCompleto,
                    // Establece idcertificador desde el modelo de vista
                };

                // Intenta crear el usuario
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Redirige al usuario a la página de inicio o al inicio de sesión

                    var resultrole = await _userRepository.AddUserToRoleAsync(model.UserName, model.Password, "Certificador");

                    if (resultrole.Succeeded)
                    {
                        Console.WriteLine("Rol asignado correctamente");
                    }
                    else
                    {
                        Console.WriteLine("No pude añadir el rol ");
                    }



                    return RedirectToAction("Login", "Account");
                }

                // Agrega errores al modelo si la creación del usuario falla
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            else {
                ViewBag.Mensaje = ModelState.ValidationState;
                return View(model); 
            }

            // Si el modelo no es válido, vuelve a mostrar el formulario con errores
            return View(model);
        }
    }


}
