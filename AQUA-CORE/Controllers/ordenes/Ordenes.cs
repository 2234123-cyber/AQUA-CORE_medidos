using AQUA_CORE.Models;

using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Ordenes
{
    public class OrdenesController : Controller
    {
        private readonly IRepositorioConceptos_ordenesservicio _repositorioConceptos_ordenesservicio;
        private readonly IRepositorioBrigada _repositorioBrigada;
        private readonly IRepositorioFuente _repositorioFuente;
        private readonly IRepositorioUbicacionMedidor _repositorioMedidor;
        private readonly IRepositorioMCalle _repositorioMaterialCalle;
        private readonly IRepositorioBanqueta _repositorioMaterialBanqueta;
        private readonly IRepositorioToma _repositorioMaterialToma;
        private readonly IRepositorioDepartamentos _repositorioDepartamento;
        private readonly IRepositorioMarcaMedidor _repositorioMarcaMedidor;
        private readonly IRepositorioOrdenes _repositorioOrdenes;
        private readonly IRepositorioUsuario _repositorioUsuario;

       public OrdenesController(IRepositorioBrigada repositorioBrigada,
            IRepositorioConceptos_ordenesservicio repositorioConceptos_ordenesservicio, IRepositorioFuente repositorioFuente,
            IRepositorioUbicacionMedidor repositorioMedidor, IRepositorioMCalle repositorioMaterialCalle,
            IRepositorioBanqueta repositorioMaterialBanqueta, IRepositorioToma repositorioMaterialToma,
            IRepositorioDepartamentos repositorioDepartamento, IRepositorioMarcaMedidor repositorioMarcaMedidor, IRepositorioOrdenes repositorioOrdenes,
            IRepositorioUsuario repousu)
        {
            _repositorioBrigada = repositorioBrigada;
            _repositorioConceptos_ordenesservicio = repositorioConceptos_ordenesservicio;
            _repositorioFuente = repositorioFuente;
            _repositorioMedidor = repositorioMedidor;
            _repositorioMaterialCalle = repositorioMaterialCalle;
            _repositorioMaterialBanqueta = repositorioMaterialBanqueta;
            _repositorioMaterialToma = repositorioMaterialToma;
            _repositorioDepartamento = repositorioDepartamento;
            _repositorioMarcaMedidor = repositorioMarcaMedidor;
            _repositorioOrdenes = repositorioOrdenes;
            _repositorioUsuario = repousu;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? page)
        {
            var ordenes = await _repositorioOrdenes.ObtenerListadov(); // Obtenemos las órdenes

            int pageSize = 10;
            int pageNumber = page ?? 1;

            var pagedOrdenes = ordenes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(ordenes.Count() / (double)pageSize);

            return View(pagedOrdenes);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.brigada = brigada;

            var problema = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.problema = problema;

            var fuente = await _repositorioFuente.ObtenerListado();
            ViewBag.fuente = fuente;

            var medidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.medidor = medidor;

            var calle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.calle = calle;

            var bannqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.banqueta = bannqueta;

            var toma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.toma = toma;

            var departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.departamento = departamento;

            var marcamedidor = await _repositorioMarcaMedidor.ObtenerListado();
            ViewBag.marcamedidor = marcamedidor;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ordenestrabajo orden)
        {

            orden.Status = "Activo";

            var brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.brigada = brigada;

            var problema = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.problema = problema;

            var fuente = await _repositorioFuente.ObtenerListado();
            ViewBag.fuente = fuente;

            var medidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.medidor = medidor;

            var calle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.calle = calle;

            var bannqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.banqueta = bannqueta;

            var toma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.toma = toma;

            var departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.departamento = departamento;

            var marcamedidor = await _repositorioMarcaMedidor.ObtenerListado();
            ViewBag.marcamedidor = marcamedidor;

            orden.Esfactibilidad = false;
            orden.FechaEjecucion = DateTime.Now ;

                await _repositorioOrdenes.CrearAsync(orden); // Aquí se debería usar el repositorio adecuado para crear la orden
                return RedirectToAction("Index");
            


            return View(orden);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id); // Cambiado al repositorio adecuado

            if (orden == null)
            {
                return NotFound();
            }

            ViewBag.brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.problema = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.fuente = await _repositorioFuente.ObtenerListado();
            ViewBag.medidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.calle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.banqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.toma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.marcamedidor = await _repositorioMarcaMedidor.ObtenerListado();

            return View(orden);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Ordenestrabajo orden)
        {

            // Si el modelo no es válido, volvemos a cargar las listas para el formulario
            ViewBag.IDBrigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.IDConcepto = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.IDFuente = await _repositorioFuente.ObtenerListado();
            ViewBag.IDMedidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.IDMaterialCalle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.IDMaterialBanqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.IDMaterialToma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.IDDepartamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.IDMarcaMedidor = await _repositorioMarcaMedidor.ObtenerListado();

            orden.Esfactibilidad = false;
            orden.FechaEjecucion = DateTime.Now;
            orden.Status = "Activo";


            await _repositorioOrdenes.ModificarAsync(orden); // Cambiado al repositorio adecuado
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> EditarResultado(int id)
        {
            var solicitud = await _repositorioOrdenes.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            ViewBag.IDBrigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.IDConcepto = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.IDFuente = await _repositorioFuente.ObtenerListado();
            ViewBag.IDMedidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.IDMaterialCalle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.IDMaterialBanqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.IDMaterialToma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.IDDepartamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.IDMarcaMedidor = await _repositorioMarcaMedidor.ObtenerListado();


            return View(solicitud);
        }

        [HttpPost]
        public async Task<IActionResult> EditarResultado(Ordenestrabajo orden)
        {
           
            ViewBag.IDBrigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.IDConcepto = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.IDFuente = await _repositorioFuente.ObtenerListado();
            ViewBag.IDMedidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.IDMaterialCalle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.IDMaterialBanqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.IDMaterialToma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.IDDepartamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.IDMarcaMedidor = await _repositorioMarcaMedidor.ObtenerListado();

            await _repositorioOrdenes.EditarResultado(orden); // Cambiado al repositorio adecuado
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id);
            // Cambiado al repositorio adecuado

            var brigada = await _repositorioBrigada.ObtenerDetalleAsyncint((int) orden.id_brigada);

            var problema = await _repositorioConceptos_ordenesservicio.ObtenerDetalleAsync((int)orden.idProblema);
           
            var fuente = await _repositorioFuente.ObtenerDetalleAsync((int)orden.id_fuente);

            var  medidor = await _repositorioMedidor.ObtenerDetalleAsyncint((int)orden.id_ubmedidor);


            var calle = await _repositorioMaterialCalle.ObtenerDetalleAsync((int)orden.id_materialcalle);

            var banqueta = await _repositorioMaterialBanqueta.ObtenerDetalleAsync((int)orden.id_materialbanqueta);

            var toma = await _repositorioMaterialToma.ObtenerDetalleAsync((int)orden.id_materialtoma);

            var departamento = await _repositorioDepartamento.ObtenerDetalleAsync((int)orden.id_departamento);

            var marcamedidor = await _repositorioMarcaMedidor.ObtenerDetalleAsync((int)orden.id_marcamedidor);

            // Si el modelo no es válido, volvemos a cargar las listas para el formulario
            ViewBag.brigada = brigada.NOMBRE;
            ViewBag.problema = problema.Descripcion;
            ViewBag.fuente = fuente.NOMBRE;
            ViewBag.medidor = medidor.Descripcion;
            ViewBag.calle = calle.material;
            ViewBag.banqueta = banqueta.material;
            ViewBag.toma = toma.material;
            ViewBag.departamento = departamento.NombreDepartamento;
            ViewBag.marcamedidor = marcamedidor.descripcion;
            return View(orden);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id); // Cambiado al repositorio adecuado

            if (orden == null)
            {
                return NotFound();
            }

            return View(orden);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id); // Cambiado al repositorio adecuado

            if (orden == null)
            {
                return NotFound();
            }

            await _repositorioOrdenes.EliminarAsync(id); // Cambiado al repositorio adecuado
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioOrdenes.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioOrdenes.Activar(id);
            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public async Task<IActionResult> ObtenerDatosUsuario(int cuenta)
        {
            var usuario = await _repositorioUsuario.ObtenerDetalleVporcuenta(cuenta);

            if (usuario == null)
            {
                return Json(null);
            }

            return Json(usuario);
        }
    }
}
