using AQUA_CORE.Models;
using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Models.Solicitud;
using AQUA_CORE.Servicios;
using iText.Commons.Utils;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Solicitudes
{
    public class SolicitudesController : Controller
    {
        private readonly IRepositorioSolicitudUsuario _repositorioSolicitud;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioRegimenFiscal _repositorioRegimenFiscal;
        private readonly IRepositorioEstados _repositorioEstados;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
        private readonly IRepositorioTipoIvas _repositorioTipoIva;
        private readonly IRepositorioPaises _repositorioPaises;
        private readonly IRepositorioMoneda _repositorioMoneda;
        private readonly IRepositorioUsuarios _repositoriousuario;
        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;
        private readonly IRepositorioColonias _repositorioColonias;
        private readonly IRepositorioMunicipio _repositorioMunicipio;
        private readonly IRepositorioTipoUsuario _repositoriotipousuario;
        private readonly IRepositorioTipoContrato _repositoriotipocontrato;
        private readonly IRepositorioComunidades _repositoriocomunidades;
        private readonly IRepositorioEstadopredio _repositorioestadoredio;
        private readonly IRepositorioRegion _repositorioregion;
        private readonly IRepositorioRutas _repositoriorutas;
        private readonly IRepositorioCalle _repositoriocalle;

        public SolicitudesController(IRepositorioSolicitudUsuario repositorioSolicitud, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService,
            IRepositorioRegimenFiscal repositorioRegimenFiscal, IRepositorioEstados repositorioEstados, IRepositorioMetodoPago repositorioMetodoPago,
            IRepositorioFormaPago repositorioFormaPago, IRepositorioCondicionesPago repositorioCondicionesPago, IRepositorioTipoIvas repositorioTipoIva,
            IRepositorioPaises repositorioPaises, IRepositorioMoneda repositorioMoneda, IRepositorioUsuarios repositorioUsuarios, IRepositorioUsoCFDI repositorioUsoCFDI, IRepositorioColonias repositorioColonias,
            IRepositorioMunicipio repositorioMunicipio, IRepositorioTipoUsuario repositoriotipousuario, IRepositorioTipoContrato repositoriotipocontrato, IRepositorioComunidades repositoriocomunidades, IRepositorioEstadopredio repositorioestadoredio,
            IRepositorioRegion repositorioregion, IRepositorioRutas repositoriorutas, IRepositorioCalle repositoriocalle) 
        {
            _repositorioSolicitud = repositorioSolicitud;
            _datosEmpresaService = datosEmpresaService;
            _repositorioRegimenFiscal = repositorioRegimenFiscal;
            _repositorioEstados = repositorioEstados;
            _repositorioMetodoPago = repositorioMetodoPago;
            _repositorioFormaPago = repositorioFormaPago;
            _repositorioCondicionesPago = repositorioCondicionesPago;
            _repositorioTipoIva = repositorioTipoIva;
            _repositorioPaises = repositorioPaises;
            _repositorioMoneda = repositorioMoneda;
            _repositoriousuario = repositorioUsuarios;
            _repositorioUsoCFDI = repositorioUsoCFDI;
            _pdfService = pdfService;
            _repositorioColonias = repositorioColonias;
            _repositorioMunicipio = repositorioMunicipio;
            _repositoriotipousuario = repositoriotipousuario;
            _repositoriotipocontrato = repositoriotipocontrato;
            _repositoriocomunidades = repositoriocomunidades;
            _repositorioestadoredio = repositorioestadoredio;
            _repositorioregion = repositorioregion;
            _repositoriorutas = repositoriorutas;
            _repositoriocalle = repositoriocalle;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? page)
        {
            var solicitudes = await _repositorioSolicitud.ObtenerListadov();

            int pageSize = 10;
            int pageNumber = page ?? 1;

            var pagedSolicitudes = solicitudes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(solicitudes.Count() / (double)pageSize);

            return View(pagedSolicitudes);
        }

        // GET: Solicitudes/Create
        public async Task<IActionResult> Create()
        {
            var listaregimen = await _repositorioRegimenFiscal.ObtenerListado();
            ViewBag.IDRegimenFiscal = listaregimen;

            var listaestado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDEstado = listaestado;

            var listaMetodoPago = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.IDMetodoPago = listaMetodoPago;

            var listaformapago = await _repositorioFormaPago.ObtenerListado();
            ViewBag.IDFormaPago = listaformapago;

            var listacondicionespago = await _repositorioCondicionesPago.ObtenerListado();
            ViewBag.IDCondicionesPago = listacondicionespago;

            var listatipoiva = await _repositorioTipoIva.ObtenerListado();
            ViewBag.IDTipoIVA = listatipoiva;

            var listaPaises = await _repositorioPaises.ObtenerListado();
            ViewBag.IDPais = listaPaises;

            var listaamoneda = await _repositorioMoneda.ObtenerListadoAsync();
            ViewBag.IDMoneda = listaamoneda;

            var listauso = await _repositorioUsoCFDI.ObtenerListado();
            ViewBag.IDUsoCFDI = listauso;

            var colonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDColonia = colonia;

            var municipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDMunicipio = municipio;

            var usuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.IDTipoUsuario = usuario;

            var contrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.IDTipoContrato = contrato;

            var comunidades = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDComunidad = comunidades;

            var estadopredio = await _repositorioestadoredio.ObtenerListado();
            ViewBag.IDEstadoPredio = estadopredio;

            var calle = await _repositoriocalle.ObtenerListado();
            ViewBag.id_calle = calle;

            return View();
        }

        // POST: Solicitudes/Create
        [HttpPost]
        public async Task<IActionResult>Create(Solicitud solicitud)
        {

            solicitud.Status = "Activo";
            if (solicitud.cuentaContable == "")
            {
                solicitud.cuentaContable = "?";
            }
            if (solicitud.Telefonouno == null)
            {
                solicitud.Telefonouno = "";
            }
            if (solicitud.Telefonodos == null)
            {
                solicitud.Telefonodos = "";
            }

            if (solicitud.solicitadopor == null)
            {
                solicitud.solicitadopor = "";
            }

            if (solicitud.parentesco == null)
            {
                solicitud.parentesco = "";
            }

            await _repositorioSolicitud.CrearAsync(solicitud);

            return RedirectToAction("Index");
        }

        // GET: Solicitudes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            ViewBag.IDRegimenFiscal = await _repositorioRegimenFiscal.ObtenerListado();
            ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDMetodoPago = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.IDFormaPago = await _repositorioFormaPago.ObtenerListado();
            ViewBag.IDCondicionesPago = await _repositorioCondicionesPago.ObtenerListado();
            ViewBag.IDTipoIVA = await _repositorioTipoIva.ObtenerListado();
            ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            ViewBag.IDMoneda = await _repositorioMoneda.ObtenerListadoAsync();
            ViewBag.IDUsoCFDI = await _repositorioUsoCFDI.ObtenerListado();
            ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDTipoUsuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.IDTipoContrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDEstadoPredio = await _repositorioestadoredio.ObtenerListado();
            ViewBag.id_calle = await _repositoriocalle.ObtenerListado();


            return View(solicitud);
        }

        // POST: Solicitudes/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Solicitud solicitud)
        {

            if (solicitud.cuentaContable == "")
            {
                solicitud.cuentaContable = "?";
            }
            if (solicitud.Telefonouno == null)
            {
                solicitud.Telefonouno = "";
            }
            if (solicitud.Telefonodos == null)
            {
                solicitud.Telefonodos = "";
            }

            if (solicitud.NoInt == null)
            {
                solicitud.NoInt = "";
            }

            if (solicitud.solicitadopor == null)
            {
                solicitud.solicitadopor = "";
            }

            if (solicitud.parentesco == null)
            {
                solicitud.parentesco = "";
            }

            ViewBag.IDRegimenFiscal = await _repositorioRegimenFiscal.ObtenerListado();
            ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDMetodoPago = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.IDFormaPago = await _repositorioFormaPago.ObtenerListado();
            ViewBag.IDCondicionesPago = await _repositorioCondicionesPago.ObtenerListado();
            ViewBag.IDTipoIVA = await _repositorioTipoIva.ObtenerListado();
            ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            ViewBag.IDMoneda = await _repositorioMoneda.ObtenerListadoAsync();
            ViewBag.IDUsoCFDI = await _repositorioUsoCFDI.ObtenerListado();
            ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDTipoUsuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.IDTipoContrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDEstadoPredio = await _repositorioestadoredio.ObtenerListado();

           

            await _repositorioSolicitud.ModificarAsync(solicitud);
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> AsignarUbicacion(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            ViewBag.idregion = await _repositorioregion.ObtenerListado();
            ViewBag.id_ruta = await _repositoriorutas.ObtenerListado();
          
            return View(solicitud);
        }

        // POST: Solicitudes/Edit/5
        [HttpPost]
        public async Task<IActionResult> AsignarUbicacion(int id, Solicitud solicitud)
        {


            await _repositorioSolicitud.AsignarUbicacionAsync(solicitud);
            return RedirectToAction("Index");
        }

        // GET: Solicitudes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            var metododepago = await _repositorioMetodoPago.ObtenerDetalleAsync(solicitud.IDMetodoPago);
            var formadepago = await _repositorioFormaPago.ObtenerDetalleAsync(solicitud.IDFormaPago);
            var regimenfiscal = await _repositorioRegimenFiscal.ObtenerDetalleAsync(solicitud.IDRegimenFiscal);
            var estados = await _repositorioEstados.ObtenerDetalleAsync(solicitud.IDEstado);
            var moneda = await _repositorioMoneda.ObtenerDetalleAsync(solicitud.IDMoneda);
            var condicionesdepago = await _repositorioCondicionesPago.ObtenerDetalleAsync(solicitud.IDCondicionesPago);
            var IVA = await _repositorioTipoIva.ObtenerDetalleAsync(solicitud.IDTipoIVA);
            var pais = await _repositorioPaises.ObtenerDetalleAsync(solicitud.IDPais);
            var colonia = await _repositorioColonias.ObtenerDetalleAsync(solicitud.IDColonia);
            var municipio = await _repositorioMunicipio.ObtenerDetalleAsync(solicitud.IDMunicipio);
            var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync(solicitud.IDTipoUsuario);
            var tipocontrato = await _repositoriotipocontrato.ObtenerDetalleAsync(solicitud.IDTipoContrato);
            var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(solicitud.IDComunidad);
            var estadopredio = await _repositorioestadoredio.ObtenerDetalleAsync(solicitud.IDEstadoPredio);
            var Region = await _repositorioregion.ObtenerDetalleAsync(solicitud.idregion);
            var Ruta = await _repositoriorutas.ObtenerDetalleAsync(solicitud.id_ruta);
            var calle = await _repositoriocalle.ObtenerDetalleAsync(solicitud.id_calle);



            ViewBag.metododepago = metododepago.Descripcion;
            ViewBag.formapago = formadepago.Descripcion;
            ViewBag.regimenfiscal = regimenfiscal.Descripcion;
            ViewBag.estados = estados.Estado;
            ViewBag.moneda = moneda.ClaveMoneda;
            ViewBag.condicionesdepago = condicionesdepago.Descripcion;
            ViewBag.IVA = IVA.Descripcion;
            ViewBag.pais = pais.Pais;
            ViewBag.colonia = colonia.NomAsentamiento;
            ViewBag.municipio = municipio.Descripcion;
            ViewBag.tipousuario = tipousuario.Descripcion;
            ViewBag.tipocontrato = tipocontrato.Descripcion;
            ViewBag.comunidad = comunidad.comunidad;
            ViewBag.estadopredio = estadopredio.Descripcion;
            if (Region==null)
            {
                ViewBag.Region = "";
            }
            else
            {
                ViewBag.Region = Region.Region;
            }
            if (Ruta == null)
            {
                ViewBag.Ruta = "";
            }
            else
            {
                ViewBag.Ruta = Region.Region;
            }

     
            ViewBag.calle = calle.Nombre;
            ViewData["calle2"] = calle.Nombre;

            if (solicitud == null)
            {
                return NotFound();
            }

            return View(solicitud);
        }

        // GET: Solicitudes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            return View(solicitud);
        }

        // POST: Solicitudes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            await _repositorioSolicitud.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GenerarReportePDFSolicitudes()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<Solicitud> enumerableAlgoritmos = await _repositorioSolicitud.ObtenerListado();
            List<Solicitud> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteSolicitudes.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var solicitudes = await _repositorioSolicitud.ObtenerListado();
                var stream = await _repositorioSolicitud.GenerarCatalogoExcelAsync(solicitudes, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_solicitudes.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Solicitudes en Excel: {ex.Message}";
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioSolicitud.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioSolicitud.Activar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
