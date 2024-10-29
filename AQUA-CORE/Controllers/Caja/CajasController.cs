using AQUA_CORE.Models.caja;
using AQUA_CORE.Controllers;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.caja
{
	public class CajasController : Controller
	{
		private readonly IRepositorioC_cajas _repositorioCajas;

		public CajasController(IRepositorioC_cajas repositorioCajas)
		{
			_repositorioCajas = repositorioCajas;
		}

		// GET: DescuentosController
		[HttpGet("Cajas/Index")]
		public async Task<IActionResult> Index()
		{
			var cajas = await _repositorioCajas.ObtenerListado();
			return View(cajas);
		}

		// GET: DescuentosController/Details/5
		public async Task<IActionResult> Details(int id)
		{
			var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
			if (caja == null)
			{
				return NotFound();
			}
			return View(caja);
		}

		// GET: DescuentosController/Create
		public ActionResult Create()
		{
			return View();
		}

		// POST: DescuentosController/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(C_cajas caja)
		{
			try
			{
				if (ModelState.IsValid)
				{
					await _repositorioCajas.CrearAsync(caja);
					return RedirectToAction(nameof(Index));
				}
				return View(caja);
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", $"Error al crear la caja: {ex.Message}");
				return View(caja);
			}
		}

		// GET: DescuentosController/Edit/5
		public async Task<IActionResult> Edit(int id)
		{
			var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
			if (caja == null)
			{
				return NotFound();
			}
			return View(caja);
		}

		// POST: DescuentosController/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, C_cajas caja)
		{
			try
			{
				if (id != caja.IDCajas)
				{
					return NotFound();
				}

				if (ModelState.IsValid)
				{
					await _repositorioCajas.ModificarAsync(caja);
					return RedirectToAction(nameof(Index));
				}
				return View(caja);
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", $"Error al editar la caja : {ex.Message}");
				return View(caja);
			}
		}

		// GET: DescuentosController/Delete/5
		public async Task<IActionResult> Delete(int id)
		{
			var caja = await _repositorioCajas.ObtenerDetalleAsync(id);
			if (caja == null)
			{
				return NotFound();
			}
			return View(caja);
		}

		// POST: DescuentosController/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id, IFormCollection collection)
		{
			try
			{
				await _repositorioCajas.EliminarAsync(id);
				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", $"Error al eliminar la caja: {ex.Message}");
				return View();
			}
		}
	}
}
