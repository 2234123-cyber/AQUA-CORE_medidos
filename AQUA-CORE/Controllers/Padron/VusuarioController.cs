using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Padron
{
    public class UsuarioController : Controller
    {
        private readonly IRepositorioVUsuario _repositorioVUsuario;

        public UsuarioController(IRepositorioVUsuario repositorioVUsuario)
        {
            _repositorioVUsuario = repositorioVUsuario;
        }

        // GET: Usuarios/Index
        public async Task<IActionResult> Index(int? page)
        {
            var usuarios = await _repositorioVUsuario.ObtenerListadoAsync();
            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual

            var pagedUsuarios = usuarios
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(usuarios.Count() / (double)pageSize);

            return View(pagedUsuarios);
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var usuario = await _repositorioVUsuario.ObtenerDetalleAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VUsuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            try
            {
                await _repositorioVUsuario.CrearAsync(usuario);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al crear el usuario: {ex.Message}";
                return View(usuario);
            }
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var usuario = await _repositorioVUsuario.ObtenerDetalleAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VUsuario usuario)
        {
            if (id != usuario.IDUsuario)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            try
            {
                await _repositorioVUsuario.ModificarAsync(usuario);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al editar el usuario: {ex.Message}";
                return View(usuario);
            }
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var usuario = await _repositorioVUsuario.ObtenerDetalleAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                await _repositorioVUsuario.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el usuario: {ex.Message}";
                return View("Error");
            }
        }
    }
}
