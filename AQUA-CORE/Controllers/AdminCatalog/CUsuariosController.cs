using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;
using AQUA_CORE.Models.Administracion;
using Microsoft.AspNetCore.Identity;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Servicios.Compras;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AQUA_CORE.Controllers.AdminCatalog
{
    public class CUsuarios : Controller
    {
        private readonly IRepositorioaspnetuser Repositorioaspnetuser;
        private readonly IRepositorioDepartamentos _repositoridepartamentos;
        private readonly IRepositorioComunidades _repositoridcomunidades;
        private readonly IRepositorioProveedores _repositorioProveedor;
        private readonly UserManager<UsuarioCore> _userManager;
        private object _usuarioService;

        public CUsuarios(IRepositorioaspnetuser _Repositorioaspnetuser, IRepositorioDepartamentos repositoridepartamentos, UserManager<UsuarioCore> userManager,IRepositorioComunidades repositorioComunidades, IRepositorioProveedores repositorioProveedores)
        {
            Repositorioaspnetuser = _Repositorioaspnetuser;
            _repositoridepartamentos = repositoridepartamentos;
            _repositoridcomunidades = repositorioComunidades;
            _repositorioProveedor= repositorioProveedores;
            _userManager = userManager;
        }

        // GET: CUsuarios
        [HttpGet("CUsuarios/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var usuarios = await Repositorioaspnetuser.ObtenerListadoAsync();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedusuarios = usuarios
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(usuarios.Count() / (double)pageSize);

            return View(usuarios);
        }

        // GET: CUsuarios/Details/5
        public async Task<IActionResult> Details(string id)
        {

            var usuario = await Repositorioaspnetuser.ObtenerDetalleAsync(id);



            if (usuario.IDProveedor > 0)
            {
                Proveedor Proveedores = await _repositorioProveedor.ObtenerDetalleAsync(usuario.IDProveedor);
                ViewBag.Proveedor = Proveedores.Empresa;
            }
            else
                { ViewBag.Proveedor = ""; }
           
            if (usuario.IDComunidad > 0)
            {
                // Obtener la lista de comunidades
                CComunidades listaComunidades = await _repositoridcomunidades.ObtenerDetalleAsync(usuario.IDComunidad);
                ViewBag.Comunidad = listaComunidades.comunidad; // Cambiado el nombre a Comunidades
            }
            else
            {
                ViewBag.Comunidad = "";
            }
            // Obtener la lista de departamentos
            if (usuario.IDDepartamento > 0)
            {
                CDepartamentos listaDepartamentos = await _repositoridepartamentos.ObtenerDetalleAsync(usuario.IDDepartamento);
                ViewBag.Departamento = listaDepartamentos.NombreDepartamento; // Cambiado el nombre a Departamentos
            }
            else
            {
                ViewBag.Departamento = "";
            }

        
            return View(usuario);
        }

        // GET: CUsuarios/Create
        public async Task<IActionResult> Create()
        {
            // Obtener la lista de proveedores
            IEnumerable<Proveedor> listaProveedores = await _repositorioProveedor.ObtenerListado();
            ViewBag.Proveedores = listaProveedores;

            // Obtener la lista de comunidades
            IEnumerable<CComunidades> listaComunidades = await _repositoridcomunidades.ObtenerListado();
            ViewBag.Comunidades = listaComunidades; // Cambiado el nombre a Comunidades

            // Obtener la lista de departamentos
            IEnumerable<CDepartamentos> listaDepartamentos = await _repositoridepartamentos.ObtenerListado();
            ViewBag.Departamentos = listaDepartamentos; // Cambiado el nombre a Departamentos

            return View();
        }


        // POST: CUsuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioCore usuario)
        {


            IEnumerable<Proveedor> listaProveedores = await _repositorioProveedor.ObtenerListado();
            ViewBag.Proveedores = listaProveedores;

            // Obtener la lista de comunidades
            IEnumerable<CComunidades> listaComunidades = await _repositoridcomunidades.ObtenerListado();
            ViewBag.Comunidades = listaComunidades; // Cambiado el nombre a Comunidades

            // Obtener la lista de departamentos
            IEnumerable<CDepartamentos> listaDepartamentos = await _repositoridepartamentos.ObtenerListado();
            ViewBag.Departamentos = listaDepartamentos; // Cambiado el nombre a Departamentos


            ViewBag.Mensaje = "";
            var user = await _userManager.FindByNameAsync(usuario.UserName);


            if (user == null)
            {
                if (usuario.IDComunidad == null)
                {
                    usuario.IDComunidad = 0;
                }
                if (usuario.PhoneNumber == null)
                {
                    usuario.PhoneNumber = "";
                }


                if (usuario.LockoutEnd == null)
                {
                    usuario.LockoutEnd = DateTime.Now;
                }




                user = new UsuarioCore()
                {
                    UserName = usuario.UserName,
                    Email = usuario.Email,
                    EmailConfirmed = usuario.EmailConfirmed,
                    NombreCompleto = usuario.NombreCompleto,
                    IDDepartamento = (int)usuario.IDDepartamento,
                    PhoneNumber = usuario.PhoneNumber,
                    Activo = true


                };
                await _userManager.CreateAsync(user, usuario.PasswordHash);

                if (usuario.IDProveedor > 0)
                {
                    await _userManager.AddToRoleAsync(user, "Proveedor");
                    return RedirectToAction(nameof(Index));
                }

                if (usuario.Cuenta >0  )
                {
                    await _userManager.AddToRoleAsync(user, "Usuario");
                    return RedirectToAction(nameof(Index));
                }

                await _userManager.AddToRoleAsync(user, "User");
                return RedirectToAction(nameof(Index));
            }
            else
            {

                ViewBag.Mensaje = "El usuario  ya se encuentran en la base, cambia nombre del usuario ";
                return View(usuario);
            }


         

        }

        // GET: CUsuarios/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            IEnumerable<Proveedor> listaProveedores = await _repositorioProveedor.ObtenerListado();
            ViewBag.Proveedores = listaProveedores;

            // Obtener la lista de comunidades
            IEnumerable<CComunidades> listaComunidades = await _repositoridcomunidades.ObtenerListado();
            ViewBag.Comunidades = listaComunidades; // Cambiado el nombre a Comunidades

            // Obtener la lista de departamentos
            IEnumerable<CDepartamentos> listaDepartamentos = await _repositoridepartamentos.ObtenerListado();
            ViewBag.Departamentos = listaDepartamentos; // Cambiado el nombre a Departamentos


            var usuario = await Repositorioaspnetuser.ObtenerDetalleAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        // POST: CUsuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( aspnetusers usuario)
        {

            IEnumerable<Proveedor> listaProveedores = await _repositorioProveedor.ObtenerListado();
            ViewBag.Proveedores = listaProveedores;

            // Obtener la lista de comunidades
            IEnumerable<CComunidades> listaComunidades = await _repositoridcomunidades.ObtenerListado();
            ViewBag.Comunidades = listaComunidades; // Cambiado el nombre a Comunidades

            // Obtener la lista de departamentos
            IEnumerable<CDepartamentos> listaDepartamentos = await _repositoridepartamentos.ObtenerListado();
            ViewBag.Departamentos = listaDepartamentos; // Cambiado el nombre a Departamentos


            try
            {
                await Repositorioaspnetuser.ModificarAsync(usuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al actualizar el usuario.");
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction(nameof(Index));

            return View(usuario);
        }

        // GET: CUsuarios/Delete/5   Delete
        public async Task<IActionResult> Delete( string id)
        {
            var usuario = await Repositorioaspnetuser.ObtenerDetalleAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            try
            {
                await Repositorioaspnetuser.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error al eliminar el usuario: {ex.Message}");
                return View("Error");
            }
        }

        public async Task<bool> Verificausuarioymail(string username, string email)
        {
            // Verificar si el usuario existe
            var userExists =await Repositorioaspnetuser.ObtenerDetallexusernameAsync(username);
            var emailExists = await Repositorioaspnetuser.ObtenerDetallexmailAsync(email);

            if (userExists!=null || emailExists!=null)
            {
                return false;// Devuelve un valor que indique que existe
            }

            return true; // Devuelve "ok" si no existe
        }

        [HttpGet]
        public async Task<IActionResult> Inhabilitar(string id)
        {
            // Verificar si el usuario existe
            await Repositorioaspnetuser.Inhabilitar(id);


            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Habilitar(string id)
        {
            // Verificar si el usuario existe
            await Repositorioaspnetuser.Habilitar(id);


            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Verific(string username, string email)
        {
            // Llamar a la función de verificación para comprobar si el usuario y el correo existen
            var isValid = await Verificausuarioymail(username, email);

            // Pasar el resultado a la vista (puedes usar ViewBag o ViewData)
            if (isValid)
            {
                ViewBag.Message = "El usuario y el correo electrónico son válidos.";
            }
            else
            {
                ViewBag.Message = "El usuario o el correo electrónico ya existen.";
            }

            // Retornar la vista 'Verific'
            return View();
        }

        public ActionResult Mapa(Guid id)
        {
            // Lógica para mostrar la vista del mapa con el id
            return View();
        }
        public IActionResult Contraseña(Guid id)
        {
          
            // Aquí podrías agregar cualquier lógica adicional si es necesario
            return View();  // Retorna la vista con el usuario
        }

    }
}
