////using AQUA_CORE.Models;
////using AQUA_CORE.Models.Clientes;
////using AQUA_CORE.Models.Compras;
////using AQUA_CORE.Servicios;
////using Microsoft.AspNetCore.Mvc;
////using OfficeOpenXml;
////using OfficeOpenXml.Style;

//namespace AQUA_CORE.Controllers.Cobranza
//{
//    public class Clientes : Controller
//    {
//        private readonly IRepositorioCliente _repositorioCliente;
//        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
//        private readonly IPdfServicioCatalogo _pdfService;
//        private readonly IRepositorioRegimenFiscal _repositorioRegimenFiscal;
//        private readonly IRepositorioEstados _repositorioEstados;
//        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
//        private readonly IRepositorioFormaPago _repositorioFormaPago;
//        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
//        private readonly IRepositorioTipoIvas _repositorioTipoIva;
//        private readonly IRepositorioPaises _repositorioPaises;
//        private readonly IRepositorioMoneda _repositorioMoneda;
//        private readonly IRepositorioUsuario _repositoriousuario;
//        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;
    


//        public Clientes(IRepositorioCliente repositorioCliente, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa repositorioEmpresa,
//             IRepositorioRegimenFiscal repositorioRegimenFiscal, IRepositorioEstados repositorioEstados, IRepositorioMetodoPago repositorioMetodoPago,
//            IRepositorioFormaPago repositorioFormaPago, IRepositorioCondicionesPago repositorioCondicionesPago, IRepositorioTipoIvas repositorioTipoIva,
//            IRepositorioPaises repositorioPaises, IRepositorioMoneda repositorioMoneda, IRepositorioUsuario repositorioUsuario, IRepositorioUsoCFDI repositorioUsoCFDI)
        
//        {
//            _repositorioCliente = repositorioCliente;
//            _datosEmpresaService = repositorioEmpresa;
//            _repositorioRegimenFiscal = repositorioRegimenFiscal;
//            _repositorioEstados = repositorioEstados;
//            _repositorioMetodoPago = repositorioMetodoPago;
//            _repositorioFormaPago = repositorioFormaPago;
//            _repositorioCondicionesPago = repositorioCondicionesPago;
//            _repositorioTipoIva = repositorioTipoIva;
//            _repositorioPaises = repositorioPaises;
//            _repositorioMoneda = repositorioMoneda;
//            _repositoriousuario = repositorioUsuario;
//            _repositorioUsoCFDI = repositorioUsoCFDI;

////            _pdfService = pdfService;


////        }

////        public async Task<IActionResult> Index(int? page)
////        {
////            var clientes = await _repositorioCliente.ObtenerListadov();

////            int pageSize = 10; // Número de elementos por página
////            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

////            var pagedClientes = clientes
////                .Skip((pageNumber - 1) * pageSize)
////                .Take(pageSize)
////                .ToList();

////            ViewBag.CurrentPage = pageNumber;
////            ViewBag.TotalPages = (int)Math.Ceiling(clientes.Count() / (double)pageSize);

////            return View(pagedClientes);
////        }

////        // GET: Cobranza/Create
////        public async Task<IActionResult> Create()
////        {

////            var listaregimen = await _repositorioRegimenFiscal.ObtenerListado();
////            ViewBag.IDRegimenFiscal = listaregimen;

////            var listaestado = await _repositorioEstados.ObtenerListado();
////            ViewBag.IDEstado = listaestado;

////            var listaMetodoPago = await _repositorioMetodoPago.ObtenerListado();
////            ViewBag.IDMetodoPago = listaMetodoPago;

////            var listaformapago = await _repositorioFormaPago.ObtenerListado();
////            ViewBag.IDFormaPago = listaformapago;

////            var listacondicionespago = await _repositorioCondicionesPago.ObtenerListado();
////            ViewBag.IDCondicionesPago = listacondicionespago;

////            var listatipoiva = await _repositorioTipoIva.ObtenerListado();
////            ViewBag.IDTipoIVA = listatipoiva;

////            var listaPaises = await _repositorioPaises.ObtenerListado();
////            ViewBag.IDPais = listaPaises;

////            var listaamoneda = await _repositorioMoneda.ObtenerListadoAsync();
////            ViewBag.IDMoneda = listaamoneda;

////            var listauso = await _repositorioUsoCFDI.ObtenerListado();
////            ViewBag.IDUsoCFDI = listauso;



////            return View();
////        }

////        // POST: Cobranza/Create
////        [HttpPost]
////        public async Task<IActionResult> Create(Cliente cliente)
////        {

////            cliente.Status = "Activo";
////            if (cliente.cuentaContable == "")
////            {
////                cliente.cuentaContable = "?";
////            }
////            if (cliente.Telefonouno == null)
////            {
////                cliente.Telefonouno = "";
////            }
////            if (cliente.Telefonodos == null)
////            {
////                cliente.Telefonodos = "";
////            }

////            await _repositorioCliente.CrearAsync(cliente);

////            return RedirectToAction("Index");
////        }

////        // GET: Cobranza/Edit/5
////        public async Task<IActionResult> Edit(int id)
////        {

////            var listaregimen = await _repositorioRegimenFiscal.ObtenerListado();
////            ViewBag.IDRegimenFiscal = listaregimen;

////            var listaestado = await _repositorioEstados.ObtenerListado();
////            ViewBag.IDEstado = listaestado;

////            var listaMetodoPago = await _repositorioMetodoPago.ObtenerListado();
////            ViewBag.IDMetodoPago = listaMetodoPago;

////            var listaformapago = await _repositorioFormaPago.ObtenerListado();
////            ViewBag.IDFormaPago = listaformapago;

////            var listacondicionespago = await _repositorioCondicionesPago.ObtenerListado();
////            ViewBag.IDCondicionesPago = listacondicionespago;

////            var listatipoiva = await _repositorioTipoIva.ObtenerListado();
////            ViewBag.IDTipoIVA = listatipoiva;

////            var listaPaises = await _repositorioPaises.ObtenerListado();
////            ViewBag.IDPais = listaPaises;

////            var listaamoneda = await _repositorioMoneda.ObtenerListadoAsync();
////            ViewBag.IDMoneda = listaamoneda;

////            var listauso = await _repositorioUsoCFDI.ObtenerListado();
////            ViewBag.IDUsoCFDI = listauso;




////            var cliente = await _repositorioCliente.ObtenerDetalleAsync(id);

////            if (cliente == null)
////            {
////                return NotFound();
////            }

////            return View(cliente);
////        }

////        // POST: Cobranza/Edit/5
////        [HttpPost]
////        public async Task<IActionResult> Edit(int id, Cliente cliente)
////        {

////            if (cliente.cuentaContable == "")
////            {
////                cliente.cuentaContable = "?";
////            }
////            if (cliente.Telefonouno == null)
////            {
////                cliente.Telefonouno = "";
////            }
////            if (cliente.Telefonodos == null)
////            {
////                cliente.Telefonodos = "";
////            }

////            if (cliente.NoInt == null)
////            {
////                cliente.NoInt = "";
////            }

////            if (!ModelState.IsValid)
////            {
////                return View(cliente);
////            }

////            await _repositorioCliente.ModificarAsync(cliente);

////            return RedirectToAction("Index");
////        }

////        // GET: Cobranza/Details/5
////        public async Task<IActionResult> Details(int id)
////        {
////            var clienteDetalle = await _repositorioCliente.ObtenerDetalleAsync(id);

            
////            var regimenfiscal = await _repositorioRegimenFiscal.ObtenerDetalleAsync(clienteDetalle.IDRegimenFiscal);
////            var estados = await _repositorioEstados.ObtenerDetalleAsync(clienteDetalle.IDEstado);
////            var moneda = await _repositorioMoneda.ObtenerDetalleAsync(clienteDetalle.IDMoneda);
////            var condicionesdepago = await _repositorioCondicionesPago.ObtenerDetalleAsync(clienteDetalle.IDCondicionesPago);
////            var IVA = await _repositorioTipoIva.ObtenerDetalleAsync(clienteDetalle.IDTipoIVA);
////            var pais = await _repositorioPaises.ObtenerDetalleAsync(clienteDetalle.IDPais);

////            var metododepago = await _repositorioMetodoPago.ObtenerDetalleAsync(clienteDetalle.IDMetodoPago);
////            var formadepago = await _repositorioFormaPago.ObtenerDetalleAsync(clienteDetalle.IDFormaPago);

////            ViewBag.metododepago = metododepago.Descripcion;
////            ViewBag.formapago = formadepago.Descripcion;
////            ViewBag.regimenfiscal = regimenfiscal.Descripcion;
////            ViewBag.estados = estados.Estado;
////            ViewBag.moneda = moneda.ClaveMoneda;
////            ViewBag.condicionesdepago = condicionesdepago.Descripcion;
////            ViewBag.IVA = IVA.Descripcion;
////            ViewBag.pais = pais.Pais;


////            ;

////            if (clienteDetalle == null)
////            {
////                return NotFound();
////            }

////            return View(clienteDetalle);
////        }

////        // GET: Cobranza/Delete/5
////        public async Task<IActionResult> Delete(int id)
////        {
////            if (id == null)
////            {
////                return NotFound();
////            }

////            try
////            {
////                var cliente = await _repositorioCliente.ObtenerDetalleAsync(id);
////                if (cliente == null)
////                {
////                    return NotFound();
////                }

////                return View(cliente);
////            }
////            catch (Exception ex)
////            {
////                ViewBag.ErrorMessage = $"Error al intentar cargar el cliente para eliminación: {ex.Message}";
////                return View("Error");
////            }
////        }

////        // POST: Cobranza/Delete/5
////        [HttpPost, ActionName("Delete")]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> ConfirmarEliminacion(int id)
////        {
////            if (id == null)
////            {
////                return NotFound();
////            }

////            try
////            {
////                var cliente = await _repositorioCliente.ObtenerDetalleAsync(id);
////                if (cliente == null)
////                {
////                    return NotFound();
////                }

////                await _repositorioCliente.EliminarAsync(id);
////                return RedirectToAction(nameof(Index));
////            }
////            catch (Exception ex)
////            {
////                ViewBag.ErrorMessage = $"Error al eliminar el cliente: {ex.Message}";
////                return View("Error");
////            }
////        }

        

////        public async Task<IActionResult> ImprimirCatalogoExcel()
////        {
////            try
////            {
////                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
////                var clientes = await _repositorioCliente.ObtenerListado();
////                var stream = await _repositorioCliente.GenerarCatalogoExcelAsync(clientes, datosEmpresa.NombreEmpresa);

////                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_clientes.xlsx");
////            }
////            catch (Exception ex)
////            {
////                // Manejo de errores
////                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Clientes en Excel: {ex.Message}";
////                return View("Error");
////            }
////        }
////        [HttpGet]
////        public async Task<IActionResult> Suspender(int id)
////        {
////            await _repositorioCliente.Suspender(id);
////            return RedirectToAction(nameof(Index));
////        }

////        [HttpGet]
////        public async Task<IActionResult> Activar(int id)
////        {
////            await _repositorioCliente.Activar(id);
////            return RedirectToAction(nameof(Index));
////        }

////        public async Task<IActionResult> GenerarReportePDF()
////        {
////            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
////            IEnumerable<Cliente> enumerableAlgoritmos = await _repositorioCliente.ObtenerListado();
////            List<Cliente> listadoAlgoritmos = enumerableAlgoritmos.ToList();

////            // Generar el reporte PDF
////            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

////            if (pdfBytes == null || pdfBytes.Length == 0)
////            {
////                return NotFound("No se pudo generar el reporte PDF.");
////            }

////            // Retornar el PDF
////            return File(pdfBytes, "application/pdf", "ReporteClientes.pdf");
////        }

////    }
////}
