using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;

namespace AQUA_CORE.Controllers
{
    public class CUsuarios : Controller
    {
        private readonly IRepositorioaspnetuser Repositorioaspnetuser;

        public CUsuarios(IRepositorioaspnetuser Repositorioaspnetuser)
        {
            Repositorioaspnetuser = Repositorioaspnetuser;
        }

        // GET: CUsuarios
        [HttpGet("CUsuarios/Index")]
        public async Task<IActionResult> Index()
        {
            var usuarios = await Repositorioaspnetuser.ObtenerListadoAsync();
            return View(usuarios);
        }

        // GET: CUsuarios/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var usuario = await Repositorioaspnetuser.ObtenerDetalleAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        // GET: CUsuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CUsuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(aspnetusers usuario)
        {
            
            
                await Repositorioaspnetuser.CrearAsync(usuario);
                return RedirectToAction(nameof(Index));
            
            return View(usuario);
        }

        // GET: CUsuarios/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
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
        public async Task<IActionResult> Edit(int id, aspnetusers usuario)
        {
            

            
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

        // GET: CUsuarios/Delete/5
        public async Task<IActionResult> Delete(int id)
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
    }
}
