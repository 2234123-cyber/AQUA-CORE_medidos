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
using System.Security.Claims;
using AQUA_CORE.Servicios.Compras;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using AQUA_CORE.Servicios.Inventario;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using AQUA_CORE.ViewsModels;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using SIAAPI.Reportes;

namespace AQUA_CORE.Controllers
{
    public class EncDevolucion : Controller
    {

        private readonly IRepositorioEncdevolucion _repositorioEncdevolucion;
        private readonly IRepositorioEncrecepcion _repositorioEncrecepcion;
        private readonly IRepositorioProveedores _repositorioProveedor;
        private readonly IRepositorioEncrequisicion _repositoriorequisicion;
        private readonly IRepositorioDetrequisicion _repositoriodetrequisicion;
        private readonly IRepositorioencordencompra _repositorioencordencompra;
        private readonly IRepositorioCarritoC _repositorioCarritoC;
        private readonly IRepositoriodetordencompra _repositoriodetordencompra;
        private readonly IRepositorioProveedores _repositorioProveedores;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;
        private readonly IRepositorioResumenT _repositorioTotales;
        private readonly IRepositorioConceptos _repositorioConceptos;
        private readonly IRepositorioCarritoRequi _repositorioCarritoR;
        private readonly IRepositorioInventario _repositorioInventario;
        private readonly IRepositorioMovimientosKardex _repositorioKardex;
        private readonly IRepositorioFolioCompras _repositorioFolioCompras;
        private readonly IRepositorioElementosOC _repositorioElementosOC;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCompras _pdfService;
        private readonly IRepositorioCarritoRecepcion _repositorioCarritoRe;
        private readonly IRepositorioDetrecepcion _repositorioDetrecepcion;
        private readonly IRepositorioCarritoDevo _repositorioCarritoDevo;
        private readonly IRepositorioDetdevo _repositorioDetdevo;
        private readonly IRepositorioMotivoCancelaciones _repositorioMotivoCancelaciones;


        public EncDevolucion(IRepositorioEncdevolucion RepositorioEncdevolucion, IRepositorioEncrecepcion RepositorioEncrecepcion, IRepositorioProveedores RepositorioProveedor, IRepositorioencordencompra Repositorioencordencompra, IRepositorioEncrequisicion Repositoriorequisicion, IRepositorioDetrequisicion Repositoriodetrequisicion,
            IRepositorioCarritoC RepositorioCarritoC, IRepositoriodetordencompra Repositoriodetordencompra,
            IRepositorioProveedores repositorioProveedores, IRepositorioMetodoPago RepositorioMetodoPago,
            IRepositorioCondicionesPago RepositorioCondicionesPago, IRepositorioFormaPago RepositorioFormaPago, IRepositorioUsoCFDI repositorioUsoCFDI, IRepositorioResumenT repositorioTotales,
            IRepositorioConceptos repositorioConceptos, IRepositorioCarritoRequi repositorioCarritoR, IRepositorioInventario repositorioInventario, IRepositorioMovimientosKardex movimientosKardex,
            IRepositorioFolioCompras repositorioFolioCompras, IRepositorioElementosOC repositorioElementosOC,
            IRespositorioDatosEmpresa repositorioEmpresa, IPdfServicioCompras pdfService,
            IRespositorioDatosEmpresa datosEmpresaService, IRepositorioCarritoRecepcion repositorioCarritoRe,
            IRepositorioDetrecepcion repositorioDetrecepcion, IRepositorioCarritoDevo repositorioCarritoDevo, IRepositorioDetdevo repositorioDetdevo, IRepositorioMotivoCancelaciones repositorioMotivoCancelaciones)
        {

            this._repositorioEncdevolucion = RepositorioEncdevolucion;
            this._repositorioEncrecepcion = RepositorioEncrecepcion;
            this._repositorioInventario = repositorioInventario;
            this._repositorioKardex = movimientosKardex;
            this._repositorioProveedor = RepositorioProveedor;
            this._repositorioencordencompra = Repositorioencordencompra;
            this._repositorioCarritoC = RepositorioCarritoC;
            this._repositoriodetordencompra = Repositoriodetordencompra;
            this._repositorioProveedores = repositorioProveedores;
            this._repositorioMetodoPago = RepositorioMetodoPago;
            this._repositorioCondicionesPago = RepositorioCondicionesPago;
            this._repositorioFormaPago = RepositorioFormaPago;
            this._repositorioUsoCFDI = repositorioUsoCFDI;
            this._repositoriorequisicion = Repositoriorequisicion;
            this._repositoriodetrequisicion = Repositoriodetrequisicion;
            this._repositorioTotales = repositorioTotales;
            this._repositorioConceptos = repositorioConceptos;
            this._repositorioCarritoR = repositorioCarritoR;
            this._repositorioFolioCompras = repositorioFolioCompras;
            this._repositorioElementosOC = repositorioElementosOC;
            this._datosEmpresaService = repositorioEmpresa;
            _pdfService = pdfService;
            this._repositorioCarritoRe = repositorioCarritoRe;
            this._repositorioDetrecepcion = repositorioDetrecepcion;
            this._repositorioCarritoDevo = repositorioCarritoDevo;
            this._repositorioDetdevo = repositorioDetdevo;
            this._repositorioMotivoCancelaciones = repositorioMotivoCancelaciones;
        }

        [HttpGet("EncDevolucion/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, string searchSerie, string searchFecha, string searchStatus, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioEncdevolucion.ObtenerListadoV();

            // Filtros de búsqueda

            if (!string.IsNullOrEmpty(searchFecha) && DateTime.TryParse(searchFecha, out DateTime fecha)) // Filtrar por fecha
            {
                listadoRegion = listadoRegion.Where(e => e.Fecha.Date == fecha.Date).ToList();
            }

            if (!string.IsNullOrEmpty(searchStatus)) // Filtrar por estado (status)
            {
                listadoRegion = listadoRegion.Where(e => e.Status == searchStatus).ToList();
            }

            // Lista de estados (Status)
            var statusList = new List<SelectListItem>
            {
                new SelectListItem { Value = "Activo", Text = "Activo" },
                new SelectListItem { Value = "Inactivo", Text = "Inactivo" },
                new SelectListItem { Value = "Cancelado", Text = "Cancelado" },
                new SelectListItem { Value = "Finalizado", Text = "Finalizado" }
            };

            // Si hay un estado seleccionado, marcarlo en el DropDownList
            if (!string.IsNullOrEmpty(searchStatus))
            {
                statusList.FirstOrDefault(x => x.Value == searchStatus).Selected = true;
            }

            // Pasar la lista de estados al ViewBag
            ViewBag.StatusList = new SelectList(statusList, "Value", "Text");

            // Ordenamiento (puedes ajustarlo según tus necesidades)
            switch (sortOrder)
            {

                case "date_desc":
                    listadoRegion = listadoRegion.OrderByDescending(e => e.Fecha).ToList();
                    break;
                case "status_desc":
                    listadoRegion = listadoRegion.OrderByDescending(e => e.Status).ToList();
                    break;

            }

            // Paginación
            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);

            // Total de elementos para la paginación
            int count = listadoRegion.Count();
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            // Pasar los filtros actuales para mantenerlos en la vista
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentSerie = searchSerie;
            ViewBag.CurrentFecha = searchFecha;
            ViewBag.CurrentStatus = searchStatus;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(encdevolucion modeloencdevolucion)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloencdevolucion);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _repositorioEncdevolucion.CrearAsync(modeloencdevolucion);

            return RedirectToAction("Index");
        }





        // MÉTODO PARA CREAR DEVOLUCIÓN DESDE RECEPCIÓN

        public async Task<IActionResult> CrearDevolucion(int id)
        {
            try
            {
                // Obtener encabezado de la recepcion
                var enc = await _repositorioEncrecepcion.ObtenerDetalleAsync(id);
                if (enc == null)
                {
                    return NotFound("Recepción no encontrada");
                }

                // Obtener detalles del proveedor
                var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(enc.IDProveedor);
                if (proveedor == null)
                {
                    return NotFound("Proveedor no encontrado");
                }

                // Obtener el ID del usuario actual
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Obtener detalles de la recepcion
                var detallerecepcion = await _repositorioDetrecepcion.ObtenerListado(id);

                foreach (var detalle in detallerecepcion)
                {
                    // Verificar si el carrito ya contiene el detalle de la recepcion
                    var carritoExistente = await _repositorioCarritoDevo.ObtenerDetalleCarritoRe(userId, detalle.IDDetRecepcion);

                    if (carritoExistente == null)
                    {
                        // Crear un nuevo registro en el carrito de devolución si no existe
                        carritodevolucion carrito = new carritodevolucion
                        {
                            IDdevo = detalle.IDRecepcion,
                            IDConcepto = detalle.IDConcepto,
                            Cantidad = detalle.Cantidad,
                            Costo = detalle.Costo,
                            Importe = detalle.Cantidad * detalle.Costo, // Cálculo del importe
                            Nota = detalle.Nota,
                            Usuario = userId,
                            IDDetExterna = detalle.IDDetRecepcion
                        };

                        await _repositorioCarritoDevo.CrearAsync(carrito);
                    }
                }

                // Crear una nueva orden de devolución
                encdevolucion orden = new encdevolucion
                {
                    Fecha = DateTime.Now,
                    Observacion = enc.Observacion,
                    IDProveedor = enc.IDProveedor,
                    IDMetodoPago = enc.IDMetodoPago,
                    IDFormaPago = enc.IDFormaPago,
                    IDCondicionesPago = enc.IDCondicionesPago,
                    IDUsoCFDI = enc.IDUsoCFDI,
                    Status="Activo"
                };

                // Obtener los conceptos del carrito del usuario
                var conceptosCarrito = await _repositorioCarritoDevo.ObtenerListadoV(userId);
                ViewBag.Carrito = conceptosCarrito;

                // Obtener listas desplegables para la vista
                IEnumerable<Proveedor> listadoP = await _repositorioProveedores.ObtenerListado();
                ViewBag.Proveedor = listadoP;

                IEnumerable<CMetodopago> listadoMP = await _repositorioMetodoPago.ObtenerListado();
                ViewBag.Metodopago = listadoMP;
                IEnumerable<CCondicionesPago> listadoCP = await _repositorioCondicionesPago.ObtenerListado();
                ViewBag.CondicionesPago = listadoCP;

                IEnumerable<CFormapago> listadoFP = await _repositorioFormaPago.ObtenerListado();
                ViewBag.Formapago = listadoFP;


                IEnumerable<CUsocfdi> listadocfdi = await _repositorioUsoCFDI.ObtenerListado();
                ViewBag.Usocfdi = listadocfdi;


                // Obtener el total del carrito
                var totales = await _repositorioTotales.ObtenerTotalesCarritoR(userId);
                ViewBag.sumatoria = totales;

                return View(orden);
            }
            catch (Exception ex)
            {
                // Capturar el error y mostrar un mensaje adecuado
                ModelState.AddModelError(string.Empty, $"Ocurrió un error: {ex.Message}");
                return RedirectToAction("Index"); // O retornar la vista con un mensaje
            }

            return RedirectToAction("Index");
        }



        [HttpPost]
        public async Task<IActionResult> CrearDevolucion(encdevolucion modelodevolucion)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError(string.Empty, "Usuario no identificado.");
                return RedirectToAction("Index");
            }

            modelodevolucion.Fecha = DateTime.Now;
            modelodevolucion.Status = "Inactivo"; // Estado inicial

            try
            {
                // Crear encabezado de devolución
                var nuevoEncabezado = await _repositorioEncdevolucion.CrearAsync(modelodevolucion);

                // Obtener los conceptos del carrito del usuario
                var conceptosCarrito = await _repositorioCarritoDevo.ObtenerListado(userId);
                if (conceptosCarrito == null || !conceptosCarrito.Any())
                {
                    ModelState.AddModelError(string.Empty, "No hay conceptos en el carrito para procesar.");
                    return View(modelodevolucion);
                }

                // Inicializar variables para los totales
                decimal totalImporte = 0;
                decimal totalIVA = 0;
                decimal totalConIVA = 0;
                int IDRecepcion = 0;

                // Procesar cada concepto del carrito
                foreach (var carrito in conceptosCarrito)
                {
                    IDRecepcion = carrito.IDdevo; // Obtener la ID de la Recepcion

                    // Obtener detalles del concepto 
                    var concepto = await _repositorioConceptos.ObtenerDetalleAsync(carrito.IDConcepto);
                    if (concepto == null)
                    {
                        throw new Exception($"El concepto con ID {carrito.IDConcepto} no fue encontrado.");
                    }

                    // Obtener el detalle externo para devolucion
                    var detalleExterno = await _repositorioDetdevo.ObtenerDetalleAsync(carrito.IDDetExterna);

                    // Calcular importes e IVA
                    var importe = carrito.Cantidad * carrito.Costo;
                    var IVA = concepto.AplicaIVA ? importe * 0.16M : 0; // Calcular IVA si aplica
                    var importeTotal = importe + IVA;

                    // Sumar a los totales
                    totalImporte += importe;
                    totalIVA += IVA;
                    totalConIVA += importeTotal;

                    // Crear un nuevo detalle de devolucion
                    var nuevoDetalleDevolución = new detdevolucion
                    {
                        IDDevolucion = nuevoEncabezado,
                        IDRecepcion = carrito.IDDetExterna,
                        IDDetRecepcion = carrito.IDDetExterna,
                        IDConcepto = carrito.IDConcepto,
                        Cantidad = carrito.Cantidad,
                        Costo = carrito.Costo,
                        Importe = importe,
                        ImporteIva = IVA,
                        ImporteTotal = importeTotal,
                        Nota = carrito.Nota,
                        Status = "Inactivo", // Estado inicial del detalle de recepcion
                        IDAlmacen = detalleExterno?.IDAlmacen ?? 0 // Asignar ID del almacén si existe, 0 si no
                    };

                    // Guardar el nuevo detalle de devolucion
                    await _repositorioDetdevo.CrearAsync(nuevoDetalleDevolución);

                    // Eliminar el concepto del carrito
                    await _repositorioCarritoDevo.EliminarAsync(carrito.IDCarrito);
                }

                // Actualizar totales en el encabezado de e3volucion
                modelodevolucion.Total = totalConIVA;
                modelodevolucion.Subtotal = totalImporte;
                modelodevolucion.IVA = totalIVA;
                await _repositorioEncdevolucion.ModificarAsync(modelodevolucion);

                // Se Marca la recepcion como "Finalizado"
                var ordenCompra = await _repositorioEncrecepcion.ObtenerDetalleAsync(IDRecepcion);
                if (ordenCompra != null)
                {
                    ordenCompra.Status = "Finalizado";
                    await _repositorioEncrecepcion.ModificarAsync(ordenCompra);
                }


                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Capturar cualquier error
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al procesar la recepción: {ex.Message}");
                return View(modelodevolucion);
            }
        }







        public async Task<IActionResult> Detalles(int id)
        {
            var enc = await _repositorioEncdevolucion.VObtenerDetalle(id);

            var rutaDetalle = await _repositorioEncdevolucion.VObtenerDetalleAsync(id);
            ViewBag.Detdebo = rutaDetalle;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var totales = await _repositorioTotales.ObtenerTotalesDevolucion(id);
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
                var ordenCompra = await _repositorioEncdevolucion.ObtenerDetalleAsync(id);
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

       


        public async Task<IActionResult> ConfirmarCancelacion(int id, string motivoCancelacion)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                // Obtener detalles de la orden de compra
                var ordenCompra = await _repositorioEncdevolucion.ObtenerDetalleAsync(id);
                if (ordenCompra == null)
                {
                    return NotFound();
                }

                // Obtener los detalles de la orden de compra
                var detrequi = await _repositorioDetdevo.ObtenerListado(id);
                foreach (detdevolucion d in detrequi)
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
                       
                            // Crear o editar el Inventario
                            try
                            {
                                if (inventario != null)
                                {
                                    existencia = inventario.Existencia;
                                    apartado = inventario.Apartado;
                                    porllegar = inventario.PorLlegar;
                                }
                                if (inventario == null) // Si no existe, crear inventario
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

                                    // Actualizar inventario
                                    inventario.PorLlegar -= d.Cantidad;
                                    await _repositorioInventario.Actualizar(inventario);
                                }
                            }
                            catch (Exception er)
                            {
                                // Manejar errores en la actualización del inventario
                            }

                            // Crear el movimiento en el kardex
                            MovimientosKardex movimientos = new MovimientosKardex
                            {
                                FechaMovimiento = DateTime.Now,
                                IDConcepto = d.IDConcepto,
                                Accion = "Cancelación Devolución",
                                Cantidad = d.Cantidad,
                                Documento = "Devolución",
                                NoDocumento = d.IDDevolucion,
                                IDAlmacen = d.IDAlmacen,
                                TipoOperacion = "N/A",
                                Existencia = existencia,
                                Apartado = apartado,
                                PorLlegar = porllegar,
                                observacion = "",
                                Usuario = userId
                            };

                            await _repositorioKardex.CrearAsync(movimientos);
                        }
                    }
                    catch (Exception e)
                    {
                        // Manejar errores relacionados con el concepto
                    }
                }

                // Guardar el motivo de la cancelación
                var motivoCancelacionObj = new motivocancelaciones
                {
                    iddocumento = id,
                    documento = "Devolución", // tipo de documento correspondiente
                    motivo = motivoCancelacion,
                    usuario = userId,
                    fecha = DateTime.Now
                };

                await _repositorioMotivoCancelaciones.CrearAsync(motivoCancelacionObj);

                // Cancelar la orden de compra
                await _repositorioencordencompra.CancelarAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cancelar la orden de compra: {ex.Message}";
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

                await _repositorioCarritoC.ModificarAsync(carrito);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Devolver el código de error y mensaje de excepción
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }



       

        [HttpPost("devolucion/{id}")]
        public async Task<IActionResult> Autorizar(int id)
        {
            try
            {
                var orden = await _repositorioEncdevolucion.ObtenerOrdenPorIdAsync(id);
                //agregar al kardex si ctrl inventario
                var rutaDetalle = await _repositorioDetdevo.ObtenerListado(id);

                foreach (detdevolucion d in rutaDetalle)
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
                            }
                            catch (Exception er)
                            {

                            }

                            MovimientosKardex movimientos = new MovimientosKardex
                            {

                                FechaMovimiento = DateTime.Now,
                                IDConcepto = d.IDConcepto,
                                Accion = "Creación Devolución",
                                Cantidad = d.Cantidad,
                                Documento = "Devolución",
                                NoDocumento = d.IDRecepcion,
                                IDAlmacen = d.IDAlmacen,
                                TipoOperacion = "N/A",
                                Existencia = existencia,
                                Apartado = apartado,
                                PorLlegar = porllegar,
                                observacion = "",
                                Usuario = ""


                            };

                            //listaresultado.Add(elementoSelect);
                            await _repositorioKardex.CrearAsync(movimientos);
                        }



                    }
                    catch (Exception e)
                    {

                    }
                }

                if (orden == null)
                {
                    return NotFound("Devolución no encontrada.");
                }

                await _repositorioEncdevolucion.AutorizarOrdenCompraAsync(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                ModelState.AddModelError("", $"Error al autorizar la Devolución: {ex.Message}");
                return View("Error");
            }
        }




        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var recepcionVista = await _repositorioEncdevolucion.ObtenerListadoV();
                var stream = await _repositorioEncdevolucion.GenerarCatalogoExcelAsync(recepcionVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_Devolución.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Devolución en Excel: {ex.Message}";
                return View("Error");
            }
        }



        public async Task<IActionResult> GenerarReportePDFDevolucion(int id)
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<vencdevolucion> enumerabledevo = await _repositorioEncdevolucion.ObtenerListadoV();
            List<vencdevolucion> listadodevo = enumerabledevo
                .Where(r => r.iddevolucion == id)  // Filtrar por el ID de la requisición
                .ToList();
            if (listadodevo == null || !listadodevo.Any())
            {
                return NotFound($"No se encontró la Devolución con ID {id}");
            }

            // Obtener los detalles específicos de la Orden Compra actual (ID)
            IEnumerable<vdetdevolucion> enumerableDetalles = await _repositorioEncdevolucion.VObtenerDetalleAsync(id);
            List<vdetdevolucion> detallesDevo = enumerableDetalles.ToList();

            if (detallesDevo == null || !detallesDevo.Any())
            {
                return NotFound($"No se encontraron detalles para la Devolución con ID {id}");
            }

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfDevolucion(listadodevo, detallesDevo);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteDevolución.pdf");
        }




        [HttpGet]
        public async Task<IActionResult> GenerarReportePDFPorFecha()
        {
            // Crear una instancia de Intervalodefecha con valores predefinidos
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),               // Fecha actual para Fechainicio
                Fechafinal = DateTime.Now   // Fecha actual + 7 días para Fechafinal
            };

            // Pasar el modelo a la vista
            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFPorFecha(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<vencdevolucion> compra = (List<vencdevolucion>)await _repositorioEncdevolucion.ObtenerListadovfechas(intervalo.Fechainicio, intervalo.Fechafinal);

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString();
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(compra, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoDevolución.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }


        //Método para generar el PDF y retornar el archivo como un arreglo de bytes

        private async Task<byte[]> GenerarListadoAsync(List<vencdevolucion> devolucion, string FILTRO)
        {

            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                // Ajustar márgenes
                document.SetMargins(50, 50, 70, 50);

                // Definir el tamaño de la fuente
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;
                float fontSize7 = 7;
                float fontSize5 = 5;

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    return null; // Si no hay logo, no generamos el PDF
                }

                // Agregar el logo
                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);
                imagen.ScaleToFit(100, 70);
                imagen.SetFixedPosition(1, 20, 670);
                document.Add(imagen);

                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                DeviceRgb ColordeReporte = new DeviceRgb(color.Red, color.Green, color.Blue);



                // Crear una tabla con una columna
                Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                // Agregar los encabezados de esta tabla en particular
                Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell);

                Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell2);

                Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell3);

                // Se crea un contenedor al que se agrega la tabla y después se agrega el contenedor al documento
                //  Div divEnc = new Div().Add(tableEncabezado);
                // divEnc.SetFixedPosition(160, 680, 450); // X, Y, Width (ajustar según sea necesario)

                document.Add(tableEncabezado);
                // Definir tamaños de fuente



                // Crear la tabla del título
                Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("Listado de Devolución").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                String fechaActual = DateTime.Now.ToLongDateString();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph(FILTRO).SetFont(font).SetFontSize(fontSize5).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize7).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));


                // Agregar el título al documento
                //  Div divTit = new Div().Add(tableTitulo).SetFixedPosition(20, 640, 600);
                document.Add(tableTitulo);

                // Crear la tabla para el listado de solicitudes
                Table table = new Table(UnitValue.CreatePointArray(new float[] { 40, 80, 100, 50, 40, 40, 40 }))
                    .SetMarginLeft(10)
                    .SetMarginRight(10)
                    .SetMarginTop(10)
                    .UseAllAvailableWidth();

                // Encabezados
                Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(font).SetFontSize(fontSize7).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NO")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("FECHA")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("PROVEEDOR")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("SUBTOTAL")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("IVA")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("TOTAL")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("STATUS")));

                int totalRegistros = devolucion.Count;
                var conteoPorEstado = devolucion.GroupBy(s => s.Status)
                                                 .Select(g => new { Estado = g.Key, Conteo = g.Count() })
                                                 .ToList();
                // Llenar las filas con los datos
                foreach (var solicitud in devolucion)
                {


                    table.AddCell(new Cell().Add(new Paragraph(solicitud.iddevolucion.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.Fecha.ToShortDateString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.Proveedor.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.Subtotal.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.IVA.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.Total.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.Status.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));



                    table.StartNewRow();
                }
                document.Add(table);

                Table resumenTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
                resumenTable.AddHeaderCell(new Cell(1, 2).Add(new Paragraph("Resumen").SetFont(font).SetFontSize(fontSize7).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBackgroundColor(ColordeReporte).SetFontColor(ColorConstants.WHITE));
                resumenTable.AddCell(new Cell().Add(new Paragraph("Total de Registros:").SetFont(font).SetFontSize(fontSize7)));
                resumenTable.AddCell(new Cell().Add(new Paragraph(totalRegistros.ToString()).SetFont(font).SetFontSize(fontSize7)));

                // Agregar la tabla de resumen al documento
                document.Add(resumenTable);

                // **Tabla de resumen (Conteo por Estado)**
                Table estadoTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
                estadoTable.AddHeaderCell(new Cell(1, 2).Add(new Paragraph("Conteo por Estado").SetFont(font).SetFontSize(fontSize7).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBackgroundColor(ColordeReporte).SetFontColor(ColorConstants.WHITE));

                //// Añadir las filas del conteo por estado
                foreach (var item in conteoPorEstado)
                {
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Estado).SetFont(font).SetFontSize(fontSize7)));
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Conteo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                }

                //// Agregar la tabla de conteo por estado al documento
                document.Add(estadoTable);

                //// Agregar la tabla al documento

                document.Close();

                // Retornar el PDF como un arreglo de bytes
                return ms.ToArray();
            }
        }







    }

}



