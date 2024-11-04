using AQUA_CORE.Models;
using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Padron
{
    public class ListadoContratoController : Controller
    {
       
        private readonly IRepositorioUsuario _repositorioUsuario;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioCalle _repositoriocalle;
        private readonly IRepositorioColonias _repositorioColonias;
        private readonly IRepositorioComunidades _repositoriocomunidades;
        private readonly IRepositorioMunicipio _repositorioMunicipio;
        private readonly IRepositorioEstados _repositorioEstados;
        private readonly IRepositorioPaises _repositorioPaises;
        private readonly IRepositorioTarifa _repositorioTarifa;
        private readonly IRepositorioGiro _repositorioGiro;

        public ListadoContratoController(IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService,
            IRepositorioCalle repositoriocalle, IRepositorioColonias repositorioColonias, IRepositorioComunidades repositoriocomunidades, IRepositorioMunicipio repositorioMunicipio, IRepositorioEstados repositorioEstados,
            IRepositorioPaises repositorioPaises, IRepositorioTarifa repositorioTarifa, IRepositorioUsuario repositorioUsuario, IRepositorioGiro repositorioGiro)
        {
           
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositoriocalle = repositoriocalle;
            _repositorioColonias = repositorioColonias;
            _repositoriocomunidades = repositoriocomunidades;
            _repositorioMunicipio = repositorioMunicipio;
            _repositorioEstados = repositorioEstados;
            _repositorioPaises = repositorioPaises;
            _repositorioTarifa = repositorioTarifa;
            _repositorioUsuario = repositorioUsuario;
            _repositorioGiro = repositorioGiro;
        }

        // GET: ListadoContrato/Index

        [HttpGet("ListadoContrato/Index")]
        public async Task<IActionResult> Index(string searchstring)
        {
            ViewBag.searchstring = searchstring;
            if (searchstring == null)
            {
                var contrato = await _repositorioUsuario.ObtenerListadov();
                return View(contrato);
            }
            else
            {
                var contrato = await _repositorioUsuario.ObtenerListadovxconcepto(searchstring);
                return View(contrato);
            }

        }

        // GET: ListadoContrato/Create
        public async Task<IActionResult> Create()
        {

            var listaCalles = await _repositoriocalle.ObtenerListado();
            ViewBag.IDCalle = listaCalles;

            var listaColonias = await _repositorioColonias.ObtenerListado();
            ViewBag.IDColonia = listaColonias;

            var listaComunidades = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDComunidad = listaComunidades;

            var listaMunicipios = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDMunicipio = listaMunicipios;

            var listaEstados = await _repositorioEstados.ObtenerListado();
            ViewBag.IDEstado = listaEstados;

            var listaPaises = await _repositorioPaises.ObtenerListado();
            ViewBag.IDPais = listaPaises;

            var listaGiro = await _repositorioGiro.ObtenerListado();
            ViewBag.IDGiro = listaGiro;

            var listaTarifa = await _repositorioTarifa.ObtenerListado();
            ViewBag.IDTarifa = listaTarifa;

            

            return View();
        }

        // POST: ListadoContrato/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario contrato)
        {

            await _repositorioUsuario.CrearAsync(contrato);

            return RedirectToAction("Index");
        }

        // GET: ListadoContrato/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var listaCalles = await _repositoriocalle.ObtenerListado();
            ViewBag.IDCalle = listaCalles;

            var listaColonias = await _repositorioColonias.ObtenerListado();
            ViewBag.IDColonia = listaColonias;

            var listaComunidades = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDComunidad = listaComunidades;

            var listaMunicipios = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDMunicipio = listaMunicipios;

            var listaEstados = await _repositorioEstados.ObtenerListado();
            ViewBag.IDEstado = listaEstados;

            var listaPaises = await _repositorioPaises.ObtenerListado();
            ViewBag.IDPais = listaPaises;

            var listaTarifa = await _repositorioTarifa.ObtenerListado();
            ViewBag.IDTarifa = listaTarifa;

            var listaGiro = await _repositorioGiro.ObtenerListado();
            ViewBag.IDGiro = listaGiro;

            var contrato = await _repositorioUsuario.ObtenerDetalleAsync(id);
            if (contrato == null)
            {
                return NotFound();
            }

            return View(contrato);
        }

        // POST: ListadoContrato/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Usuario contrato)
        {
           
                await _repositorioUsuario.ModificarAsync(contrato);
                return RedirectToAction("Index");

        }


        // GET: ListadoContrato/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var usuarioDetalle = await _repositorioUsuario.ObtenerDetalleAsync(id);

            var calle = await _repositoriocalle.ObtenerDetalleAsync(usuarioDetalle.IDCalle);
            var colonia = await _repositorioColonias.ObtenerDetalleAsync(usuarioDetalle.IDColonia);
            var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(usuarioDetalle.IDComunidad);
            var municipio = await _repositorioMunicipio.ObtenerDetalleAsync(usuarioDetalle.IDMunicipio);
            var estado = await _repositorioEstados.ObtenerDetalleAsync(usuarioDetalle.IDEstado);
            var pais = await _repositorioPaises.ObtenerDetalleAsync(usuarioDetalle.IDPais);
            var tarifa = await _repositorioTarifa.ObtenerDetalleAsynci(usuarioDetalle.IDTarifa);
            var giro = await _repositorioGiro.ObtenerDetalleAsync(usuarioDetalle.IDGiro);


            ViewBag.Calle = calle.Nombre;
            ViewBag.Colonia = colonia.NomAsentamiento;
            ViewBag.Comunidad = comunidad.comunidad;
            ViewBag.Municipio = municipio.Descripcion;
            ViewBag.Estado = estado.Estado;
            ViewBag.Pais = pais.Pais;
            ViewBag.Tarifa = tarifa.descripcion_Tarifa;
            ViewBag.Giro = giro.codgir;

            if (usuarioDetalle == null)
            {
                return NotFound();
            }


            return View(usuarioDetalle);
        }


        // GET: ListadoContrato/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var contrato = await _repositorioUsuario.ObtenerDetalleAsync(id);
            if (contrato == null)
            {
                return NotFound();
            }

            return View(contrato);
        }

        // POST: ListadoContrato/Delete/5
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
                await _repositorioUsuario.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el contrato: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var contrato = await _repositorioUsuario.ObtenerListado();
                var stream = await _repositorioUsuario.GenerarCatalogoExcelAsync(contrato, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_ListadoContrato.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catalogo de Listado de contrato en Excel: {ex.Message}";
                return View("Error");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioUsuario.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioUsuario.Activar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
