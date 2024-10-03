using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Servicios.Compras;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AQUA_CORE.Controllers.Compras
{
    public class ProveedoresController : Controller
    {
        private readonly IRepositorioProveedores _repositorioProveedor;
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
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public ProveedoresController(IRepositorioProveedores repositorioProveedor, 
            IRepositorioRegimenFiscal repositorioRegimenFiscal, IRepositorioEstados repositorioEstados, IRepositorioMetodoPago repositorioMetodoPago,
            IRepositorioFormaPago repositorioFormaPago, IRepositorioCondicionesPago repositorioCondicionesPago, IRepositorioTipoIvas repositorioTipoIva, 
            IRepositorioPaises repositorioPaises, IRepositorioMoneda repositorioMoneda, IRepositorioUsuarios repositorioUsuarios, IRepositorioUsoCFDI repositorioUsoCFDI, 
            IRespositorioDatosEmpresa repositorioEmpresa, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioProveedor = repositorioProveedor;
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
            this._datosEmpresaService = repositorioEmpresa;
            _pdfService = pdfService;
        }

        // GET: Proveedores
        public async Task<IActionResult> Index(int? page)
        {
            var proveedores = await _repositorioProveedor.ObtenerListadov();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedProveedores = proveedores
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(proveedores.Count() / (double)pageSize);

            return View(pagedProveedores);
        }

        // GET: Proveedores/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(id);

            var metododepago = await _repositorioMetodoPago.ObtenerDetalleAsync(proveedor.IDMetodoPago);
            var formadepago = await _repositorioFormaPago.ObtenerDetalleAsync(proveedor.IDFormaPago);
            var regimenfiscal = await _repositorioRegimenFiscal.ObtenerDetalleAsync(proveedor.IDRegimenFiscal);
            var estados = await _repositorioEstados.ObtenerDetalleAsync(proveedor.IDEstado);
            var moneda = await _repositorioMoneda.ObtenerDetalleAsync(proveedor.IDMoneda);
            var condicionesdepago = await _repositorioCondicionesPago.ObtenerDetalleAsync(proveedor.IDCondicionesPago);
            var IVA = await _repositorioTipoIva.ObtenerDetalleAsync(proveedor.IDTipoIVA);
            var pais = await _repositorioPaises.ObtenerDetalleAsync(proveedor.IDPais);



            ViewBag.metododepago = metododepago.Descripcion;
            ViewBag.formapago= formadepago.Descripcion;
            ViewBag.regimenfiscal = regimenfiscal.Descripcion;
            ViewBag.estados = estados.Estado;
            ViewBag.moneda = moneda.ClaveMoneda;
            ViewBag.condicionesdepago = condicionesdepago.Descripcion;
            ViewBag.IVA = IVA.Descripcion;
            ViewBag.pais = pais.Pais;
           


            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // GET: Proveedores/Create
        public async Task<IActionResult> CreateAsync()
        {
            Proveedor prov = new Proveedor();
            prov.Servicio = 10;
            prov.Tentrego = 10;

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



            return View(prov);
        }

        // POST: Proveedores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proveedor proveedor)
        {
            proveedor.Status = "Activo";
            if (proveedor.cuentaContable == "")
            {
                proveedor.cuentaContable = "?";
            }
            if (proveedor.Telefonouno == null)
            {
                proveedor.Telefonouno = "";
            }
            if (proveedor.Telefonodos== null)
            {
                proveedor.Telefonodos = "";
            }

            if(proveedor.NoInt==null)
            {
                proveedor.NoInt = "";
            }
                await _repositorioProveedor.CrearAsync(proveedor);
                return RedirectToAction(nameof(Index));


        }

        // GET: Proveedores/Edit/5
        public async Task<IActionResult> Edit(int id)
        {


            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(id);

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


          

            return View(proveedor);
        }

        // POST: Proveedores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proveedor proveedor)
        {
            if (proveedor.cuentaContable == "")
            {
                proveedor.cuentaContable = "?";
            }
            if (proveedor.Telefonouno == null)
            {
                proveedor.Telefonouno = "";
            }
            if (proveedor.Telefonodos == null)
            {
                proveedor.Telefonodos = "";
            }

            if (proveedor.NoInt == null)
            {
                proveedor.NoInt = "";
            }

            try
                {
                    await _repositorioProveedor.ModificarAsync(proveedor);
                }
                catch (Exception ex)
                {
                    // Manejo de errores
                    ModelState.AddModelError(string.Empty, "Error al actualizar el proveedor.");
                    Console.WriteLine(ex.Message);
                }
                return RedirectToAction(nameof(Index));
         

     
        }

        // GET: Proveedores/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // POST: Proveedores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repositorioProveedor.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioProveedor.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioProveedor.Activar(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetDatosUsuario(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del usuario no es válido.");
            }

            try
            {
                var usuario = await _repositoriousuario.ObtenerUsuarioPorCuenta(id);
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado.");
                }

                return Json(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }



        public async Task<IActionResult> GenerarReportePDFProveedor()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<vproveedor> enumerableProveedor = await _repositorioProveedor.ObtenerListadov();
            List<vproveedor> listadoProveedor = enumerableProveedor.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoProveedor);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteProveedor.pdf");
        }





        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var proveedorVista = await _repositorioProveedor.ObtenerListadov();
                var stream = await _repositorioProveedor.GenerarCatalogoExcelAsync(proveedorVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_proveedor.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Proveedor en Excel: {ex.Message}";
                return View("Error");
            }
        }


    }
}
