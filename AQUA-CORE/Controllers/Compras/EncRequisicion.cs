using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Document = iText.Layout.Document;
using Table = iText.Layout.Element.Table;
using Cell = iText.Layout.Element.Cell;
using Border = iText.Layout.Borders.Border;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Image = iText.Layout.Element.Image;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Servicios.Compras;
using System.Security.Claims;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using AQUA_CORE.Servicios.Inventario;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Controllers
{
    public class EncRequisicionController : Controller
    {
        private readonly IRepositorioProveedores _repositorioProveedor;
        private readonly IRepositorioConceptos _repositorioConceptos;
        private readonly IRepositorioEncrequisicion _repositoriorequisicion;
        private readonly IRepositorioCarritoC _repositorioCarritoC;
        private readonly IRepositorioDetrequisicion _repositorioDetrequisicion;
        private readonly IRepositorioProveedores _repositorioProveedores;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;
        private readonly IRepositorioDetrequisicion _repositoriodetrequisicion;
        private readonly IRepositorioResumenT _repositorioTotales;
        private readonly IRepositorioInventario _repositorioInventario;
        private readonly IRepositorioMovimientosKardex _repositorioKardex;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCompras _pdfService;


        public EncRequisicionController(IRepositorioProveedores repositorioProveedor, IRepositorioEncrequisicion Repositoriorequisicion, IRepositorioDetrequisicion repositorioDetrequisicion,
            IRepositorioCarritoC RepositorioCarritoC, IRepositorioProveedores RepositorioProveedores, IRepositorioMetodoPago RepositorioMetodoPago,
            IRepositorioCondicionesPago RepositorioCondicionesPago, IRepositorioFormaPago RepositorioFormaPago, IRepositorioUsoCFDI repositorioUsoCFDI, IRepositorioConceptos repositorioConceptos, 
            IRepositorioDetrequisicion repositoriodetrequisicion, IRepositorioResumenT repositorioTotales, IRepositorioInventario RepositorioInventario, IRepositorioMovimientosKardex repositorioKardex,
            IRespositorioDatosEmpresa repositorioEmpresa, IPdfServicioCompras pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioInventario = RepositorioInventario;
            _repositorioProveedor = repositorioProveedor;
            this._repositoriorequisicion = Repositoriorequisicion;
            this._repositorioCarritoC = RepositorioCarritoC;
            this._repositorioDetrequisicion = repositorioDetrequisicion;
            this._repositorioProveedores = RepositorioProveedores;
            this._repositorioMetodoPago = RepositorioMetodoPago;
            this._repositorioCondicionesPago = RepositorioCondicionesPago;
            this._repositorioFormaPago = RepositorioFormaPago;
            this._repositorioUsoCFDI = repositorioUsoCFDI;
            _repositorioConceptos = repositorioConceptos;
            _repositoriodetrequisicion = repositoriodetrequisicion;
            _repositorioTotales = repositorioTotales;
            _repositorioKardex = repositorioKardex;
            this._datosEmpresaService = repositorioEmpresa;
            _pdfService = pdfService;
        }

        [HttpGet("EncRequisicion/Index")]

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, string searchFecha, string searchStatus, int page = 1, int pageSize = 10)
        {
            // Si hay nueva búsqueda, reiniciar a la página 1
            if (searchString != null || searchFecha != null || searchStatus != null)
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            // Guardamos los filtros actuales en ViewData para mantenerlos a lo largo de la paginación
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentFecha"] = searchFecha;
            ViewData["CurrentStatus"] = searchStatus;

            // Obtenemos la lista completa desde el repositorio
            var listadoRegion = await _repositoriorequisicion.ObtenerListadoV();

            // Filtramos los resultados por número de requisición
            if (!String.IsNullOrEmpty(searchString))
            {
                listadoRegion = listadoRegion.Where(r => r.IDRequisicion.ToString().Contains(searchString)).ToList();
            }

            // Filtramos por fecha si se proporcionó y es válida
            if (!String.IsNullOrEmpty(searchFecha) && DateTime.TryParse(searchFecha, out DateTime fecha))
            {
                listadoRegion = listadoRegion.Where(r => r.Fecha.Date == fecha.Date).ToList();
            }
            var statusList = new List<SelectListItem>
    {
        new SelectListItem { Value = "Activo", Text = "Activo" },
      
        new SelectListItem { Value = "Cancelado", Text = "Cancelado" },
        new SelectListItem { Value = "Finalizado", Text = "Finalizado" }
    };
            if (!string.IsNullOrEmpty(searchStatus))
            {
                statusList.FirstOrDefault(x => x.Value == searchStatus).Selected = true;
            }

            // Pasar la lista de estatus al ViewBag
            ViewBag.StatusList = new SelectList(statusList, "Value", "Text", searchStatus);
            // Filtramos por status
            if (!String.IsNullOrEmpty(searchStatus))
            {
                listadoRegion = listadoRegion.Where(r => r.Status.Equals(searchStatus, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Ordenamos los resultados si es necesario (esto depende del valor de sortOrder si lo implementas)
            // listadoRegion = SortByOrder(listadoRegion, sortOrder);

            // Contamos el número total de elementos después del filtro
            int count = listadoRegion.Count();

            // Paginamos los resultados filtrados
            var elementosPaginados = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize).ToList();
          
            // Calculamos el número total de páginas
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;

            return View(elementosPaginados);
        }

        public async Task<IActionResult> Crear(int IDProveedor)
        {
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(IDProveedor);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var totales = await _repositorioTotales.ObtenerTotalesCarrito(userId);
            ViewBag.sumatoria = totales;
            // Obtener los conceptos desde el repositorio de carrito
            var conceptosCarrito = await _repositorioCarritoC.ObtenerListadoV(userId);
            ViewBag.Carrito = conceptosCarrito;
            IEnumerable<SelectListItem> listado = await _repositorioProveedores.GetComboProveedores(IDProveedor);
            ViewBag.Proveedores = listado;
            ViewData["Proveedores"] = listado;

            IEnumerable<SelectListItem> listadoMP = await _repositorioMetodoPago.getcombo(proveedor.IDMetodoPago);
            ViewBag.Metodopago = listadoMP;

            IEnumerable<SelectListItem> listadoCP = await _repositorioCondicionesPago.GetCombo(proveedor.IDCondicionesPago);

            ViewBag.CondicionesPago = listadoCP;

            IEnumerable<SelectListItem> listadoFP = await _repositorioFormaPago.getcombo(proveedor.IDFormaPago);
            ViewBag.FormaPago = listadoFP;

            IEnumerable<SelectListItem> listadoUCFDI = await _repositorioUsoCFDI.getcombo(proveedor.IDUsoCFDI);
            ViewBag.UsoCFDI = listadoUCFDI;
           
            
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(Encrequisicion modeloEncrequisicion )
        {
            int IDAlmacen = 1;//por defecto

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(modeloEncrequisicion.IDProveedor);

            modeloEncrequisicion.Fecha = DateTime.Now;
            modeloEncrequisicion.Status = "Activo";
            modeloEncrequisicion.UserID = userId;
            modeloEncrequisicion.IDMoneda = proveedor.IDMoneda;
            if (modeloEncrequisicion.Observacion ==null)
            {
                modeloEncrequisicion.Observacion = "";
            }
            try
            {
                // Inserta el encabezado y obtiene el ID del encabezado recién insertado

                var nuevoRegistro = await _repositoriorequisicion.CrearAsync(modeloEncrequisicion);

                // Insertar detalles
                try
                {
                    
                    List<Detrequisicion> listaresultado = new List<Detrequisicion>();

                    var listadoCarrito = await _repositorioCarritoC.ObtenerListado(userId);
                    decimal sumaimporte = 0;
                    decimal sumaimporteIVA = 0;
                    decimal sumaimporteT = 0;
                    foreach (CarritoC c in listadoCarrito)
                    {
                        var concepto = await _repositorioConceptos.ObtenerDetalleAsync(c.IDConcepto);

                        
                        decimal importe = (c.Cantidad * c.Precio);
                        decimal IVA = 0;
                        decimal importeT = (c.Cantidad * c.Precio);
                        if (concepto.AplicaIVA)
                        {
                            IVA = importe * 0.16M;
                            importeT = importe + IVA;
                        }

                        sumaimporte += (c.Cantidad * c.Precio);
                        sumaimporteIVA += IVA;
                        sumaimporteT += importeT;
                        Detrequisicion elementoSelect = new Detrequisicion
                        {
                            
                            IDRequisicion = nuevoRegistro,
                            IDConcepto = c.IDConcepto,
                            Cantidad = c.Cantidad,
                            Costo = c.Precio,
                            Descuento = 0,
                            Importe = importe,
                            IVA = concepto.AplicaIVA,
                            ImporteIVA = IVA,
                            ImporteTotal = importeT,
                            Nota = c.Nota,
                            IDAlmacen = IDAlmacen,
                            Suministro = 0,
                            Status = "Activo",
                           
                            
                        };

                        //listaresultado.Add(elementoSelect);
                        await _repositorioDetrequisicion.CrearAsync(elementoSelect);
                        await _repositorioCarritoC.EliminarAsync(c.IDCarrito);

                        //agregar al kardex si ctrl inventario
                        try
                        {
                            if (concepto.CtrlInventario)
                            {
                                var rutaDetalle = await _repositoriodetrequisicion.ObtenerListado(nuevoRegistro);

                                foreach (Detrequisicion d in rutaDetalle)
                                {
                                    decimal existencia = 0;
                                    decimal apartado = 0;
                                    decimal porllegar = 0;
                                    var inventario = await _repositorioInventario.ObtenerPorConceptoAlmacen(c.IDConcepto, d.IDAlmacen);
                                    //crear o editar el Inventario
                                   
                                    try
                                    {
                                        if (inventario!=null)
                                        {
                                            existencia = inventario.Existencia;
                                            apartado = inventario.Apartado;
                                            porllegar = inventario.PorLlegar;
                                        }
                                        if (inventario == null) // modificar inventario
                                        {
                                          
                                            InventarioAlmacen inventarioAlmacen = new InventarioAlmacen
                                            {

                                                IDConcepto = d.IDConcepto,
                                                IDAlmacen = d.IDAlmacen,
                                                Existencia = 0,
                                                PorLlegar = 0,
                                                Apartado = 0,
                                                Disponible = 0
                                            };

                                            await _repositorioInventario.Agregar(inventarioAlmacen);
                                        }
                                    }
                                    catch (Exception er)
                                    {

                                    }
                                    
                                    MovimientosKardex movimientos = new MovimientosKardex
                                    {

                                        FechaMovimiento = DateTime.Now,
                                        IDConcepto = d.IDConcepto,
                                        Accion = "Creación Requisición",
                                        Cantidad = d.Cantidad,
                                        Documento = "Requisición",
                                        NoDocumento = nuevoRegistro,
                                        IDAlmacen = d.IDAlmacen,
                                        TipoOperacion = "N/A",
                                        Existencia = existencia,
                                        Apartado = apartado,
                                        PorLlegar = porllegar,
                                        observacion = "",
                                        Usuario = userId


                                    };

                                    //listaresultado.Add(elementoSelect);
                                    await _repositorioKardex.CrearAsync(movimientos);
                                }
                            }
                            
                        }
                        catch (Exception e)
                        {

                        }
                    }
                    var enc = await _repositoriorequisicion.ObtenerDetalle(nuevoRegistro);
                    enc.Total = sumaimporteT;
                    enc.Subtotal =sumaimporte;
                    enc.IVA = sumaimporteIVA;
                    await _repositoriorequisicion.ModificarAsync(enc);

                    
                    
                }
                catch (Exception e)
                {

                }
                Console.WriteLine("Datos insertados correctamente");
                return RedirectToAction("Index");

            }

            catch (Exception ex)
            {
                ViewBag.Metodopago = await _repositorioMetodoPago.ObtenerListado();
                ViewBag.CondicionesPago = await _repositorioCondicionesPago.ObtenerListado();
                ViewBag.FormaPago = await _repositorioFormaPago.ObtenerListado();
                ViewBag.UsoCFDI = await _repositorioUsoCFDI.ObtenerListado();

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");

                // Volver a cargar los conceptos en caso de error
                var conceptosCarrito = await _repositorioCarritoC.ObtenerListadoV(userId);
                ViewBag.Carrito = conceptosCarrito;
                return View(modeloEncrequisicion);
            }

        }


      

        public async Task<IActionResult> Detalles(int id)
        {
            var enc = await _repositoriorequisicion.VObtenerDetalle(id);

            var rutaDetalle = await _repositoriorequisicion.VObtenerDetalleAsync(id);
            ViewBag.DetRequi = rutaDetalle;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var totales = await _repositorioTotales.ObtenerTotalesRequi(id);
            ViewBag.sumatoria = totales;

            return View(enc);
        }

        public async Task<IActionResult> Cancelar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var ordenCompra = await _repositoriorequisicion.ObtenerDetalle(id);
                if (ordenCompra == null)
                {
                    return NotFound();
                }

                // Aquí se establece si la orden está cancelada o no
                ViewBag.IsCancelled = ordenCompra.Status == "Cancelado";

                return View(ordenCompra);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar la orden de compra para cancelación: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost, ActionName("Cancelar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarCancelacion(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);


            try
            {
                var requi = await _repositoriorequisicion.ObtenerDetalle(id);
                if (requi == null)
                {
                    return NotFound();
                }
                var detrequi = await _repositoriodetrequisicion.ObtenerListado(id);
                foreach (Detrequisicion d in detrequi)
                {
                    var concepto = await _repositorioConceptos.ObtenerDetalleAsync(d.IDConcepto);
                    try
                    {
                        if (concepto.CtrlInventario)
                        {
                            decimal existencia = 0;
                            decimal apartado = 0;
                            decimal porllegar = 0;
                            var inventario = await _repositorioInventario.ObtenerPorConceptoAlmacen(d.IDConcepto, d.IDAlmacen);
                            //crear o editar el Inventario
                            try
                            {
                                if (inventario != null)
                                {
                                    existencia = inventario.Existencia;
                                    apartado = inventario.Apartado;
                                    porllegar = inventario.PorLlegar;
                                }
                                if (inventario == null) // modificar inventario
                                    {
                                      
                                        InventarioAlmacen inventarioAlmacen = new InventarioAlmacen
                                        {

                                            IDConcepto = d.IDConcepto,
                                            IDAlmacen = d.IDAlmacen,
                                            Existencia = 0,
                                            PorLlegar = 0,
                                            Apartado = 0,
                                            Disponible = 0
                                        };

                                        await _repositorioInventario.Agregar(inventarioAlmacen);
                                }
                                else
                                {
                                    existencia = inventario.Existencia;
                                }
                            }
                            catch (Exception er)
                            {

                            }

                            MovimientosKardex movimientos = new MovimientosKardex
                            {

                                FechaMovimiento = DateTime.Now,
                                IDConcepto = d.IDConcepto,
                                Accion = "Cancelación Requisición",
                                Cantidad = d.Cantidad,
                                Documento = "Requisición",
                                NoDocumento = d.IDRequisicion,
                                IDAlmacen = d.IDAlmacen,
                                TipoOperacion = "N/A",
                                Existencia = existencia,
                                Apartado = apartado,
                                PorLlegar = porllegar,
                                observacion = "",
                                Usuario = userId


                            };

                            //listaresultado.Add(elementoSelect);
                            await _repositorioKardex.CrearAsync(movimientos);
                            
                        }

                    }
                    catch (Exception e)
                    {

                    }
                }

                await _repositoriorequisicion.CancelarAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cancelar la requisición: {ex.Message}";
                return View("Error");
            }
        }


        [HttpPost]
        public async Task<IActionResult> Edititem(int id, decimal cantidad, string nota, decimal precio)
        {
            if (nota == null)
            {
                nota = "";
            }
            var carrito = await _repositorioCarritoC.ObtenerDetalleAsync(id);
            carrito.Precio = precio;
            carrito.Cantidad = cantidad;
            carrito.Nota = nota;

            try
            {
                // Registro de los valores recibidos

                await _repositorioCarritoC.ModificarAsync(carrito);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Devolver el código de error y mensaje de excepción
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }




        public async Task<IActionResult> GenerarReportePDFRequisicion(int id)
        {
            // Obtener la requisición específica (solo la que corresponde al ID)
            IEnumerable<VEncrequisicion> enumerableRequisicion = await _repositoriorequisicion.ObtenerListadoV();
            List<VEncrequisicion> listadoRequi = enumerableRequisicion
                .Where(r => r.IDRequisicion == id)  // Filtrar por el ID de la requisición
                .ToList();

            if (listadoRequi == null || !listadoRequi.Any())
            {
                return NotFound($"No se encontró la requisición con ID {id}");
            }

            // Obtener los detalles específicos de la requisición actual (ID)
            IEnumerable<VDetrequisicion> enumerableDetalles = await _repositoriorequisicion.VObtenerDetalleAsync(id);
            List<VDetrequisicion> detallesRequisicion = enumerableDetalles.ToList();

            if (detallesRequisicion == null || !detallesRequisicion.Any())
            {
                return NotFound($"No se encontraron detalles para la requisición con ID {id}");
            }

            // Generar el PDF solo con la requisición y sus detalles
            byte[] pdfBytes = await _pdfService.CreatePdfRequi(listadoRequi, detallesRequisicion);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteRequisicion.pdf");
        }







        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var requisicionVista = await _repositoriorequisicion.ObtenerListadoV();
                var stream = await _repositoriorequisicion.GenerarCatalogoExcelAsync(requisicionVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_requisicion.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Requisición en Excel: {ex.Message}";
                return View("Error");
            }
        }

    }

}



