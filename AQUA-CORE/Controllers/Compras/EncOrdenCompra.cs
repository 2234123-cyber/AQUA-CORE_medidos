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

namespace AQUA_CORE.Controllers
{
    public class EncOrdenCompraController : Controller
    {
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
        private readonly IRepositorioMotivoCancelaciones _repositorioMotivoCancelaciones;

        public EncOrdenCompraController(IRepositorioProveedores RepositorioProveedor, IRepositorioencordencompra Repositorioencordencompra, IRepositorioEncrequisicion Repositoriorequisicion, IRepositorioDetrequisicion Repositoriodetrequisicion,
            IRepositorioCarritoC RepositorioCarritoC, IRepositoriodetordencompra Repositoriodetordencompra, 
            IRepositorioProveedores repositorioProveedores, IRepositorioMetodoPago RepositorioMetodoPago,
            IRepositorioCondicionesPago RepositorioCondicionesPago, IRepositorioFormaPago RepositorioFormaPago, IRepositorioUsoCFDI repositorioUsoCFDI, IRepositorioResumenT repositorioTotales, 
            IRepositorioConceptos repositorioConceptos, IRepositorioCarritoRequi repositorioCarritoR, IRepositorioInventario repositorioInventario, IRepositorioMovimientosKardex movimientosKardex, 
            IRepositorioFolioCompras repositorioFolioCompras, IRepositorioElementosOC repositorioElementosOC,
            IRespositorioDatosEmpresa repositorioEmpresa, IPdfServicioCompras pdfService, IRespositorioDatosEmpresa datosEmpresaService, IRepositorioMotivoCancelaciones RepositorioMotivoCancelaciones)
        {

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
            _repositoriodetrequisicion = Repositoriodetrequisicion;
            _repositorioTotales = repositorioTotales;
            _repositorioConceptos = repositorioConceptos;
            _repositorioCarritoR = repositorioCarritoR;
            _repositorioFolioCompras = repositorioFolioCompras;
            _repositorioElementosOC = repositorioElementosOC;
            this._datosEmpresaService = repositorioEmpresa;
            _pdfService = pdfService;
            _repositorioMotivoCancelaciones = RepositorioMotivoCancelaciones;
        }


        [HttpGet("EncOrdenCompra/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, string searchSerie, string searchFecha, string searchStatus, int page = 1, int pageSize = 10)
        {
            // Obtención del listado
            var listadoRegion = await _repositorioencordencompra.ObtenerListadoV();



            // Filtros de búsqueda
            if (!string.IsNullOrEmpty(searchString)) // Filtrar por número de orden
            {
                listadoRegion = listadoRegion.Where(e => e.Numero.ToString().Contains(searchString)).ToList();
            }

            if (!string.IsNullOrEmpty(searchSerie)) // Filtrar por serie
            {
                listadoRegion = listadoRegion.Where(e => e.Serie.Contains(searchSerie)).ToList();
            }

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
                case "order_desc":
                    listadoRegion = listadoRegion.OrderByDescending(e => e.Numero).ToList();
                    break;
                case "date_desc":
                    listadoRegion = listadoRegion.OrderByDescending(e => e.Fecha).ToList();
                    break;
                case "status_desc":
                    listadoRegion = listadoRegion.OrderByDescending(e => e.Status).ToList();
                    break;
                default:
                    listadoRegion = listadoRegion.OrderByDescending(e => e.Numero).ToList(); // Orden ascendente por defecto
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
        public async Task<IActionResult> Crear(encordencompra modeloencordencompra)
        {
            int IDAlmacen = 1; //por defecto preguntar
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            modeloencordencompra.Fecha = DateTime.Now;
            modeloencordencompra.Status = "Inactivo";
            modeloencordencompra.UserID = userId;
            modeloencordencompra.Ticket = "";
            if (modeloencordencompra.Observacion == null)
            {
                modeloencordencompra.Observacion = "";

            }
            if (modeloencordencompra.Entregaren == null)
            {
                modeloencordencompra.Entregaren = "";

            }
            int folio = 0;
            string serie = "A";
            int IDFolio = 0;
            try // obtener folio y serie de la tabla folicompras
            {
                var listadofolio = await _repositorioFolioCompras.ObtenerListado();

                // Filtrar por la serie "A"
                var folioCompra = listadofolio.FirstOrDefault(s => s.Serie == serie);

                // Si existe algún resultado, asignar el folio
                if (folioCompra != null)
                {
                    folio = folioCompra.Folio;
                    IDFolio = folioCompra.ID;
                    // Asumiendo que existe una propiedad Folio
                }
            }
            catch (Exception e)
            {
                // Manejo de la excepción
            }
            modeloencordencompra.Numero = folio + 1;
            modeloencordencompra.Serie = serie;
            try
            {
                // Inserta el encabezado y obtiene el ID del encabezado recién insertado

                var nuevoRegistro = await _repositorioencordencompra.CrearAsync(modeloencordencompra);
                //actualizar folio
                var foliosL = await _repositorioFolioCompras.ObtenerDetalleAsync(IDFolio);
                foliosL.Folio = modeloencordencompra.Numero;

                await _repositorioFolioCompras.ModificarAsync(foliosL);



                // Insertar detalles
              
                try
                {
                  
                    List<detordencompra> listaresultado = new List<detordencompra>();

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
                        detordencompra elementoSelect = new detordencompra
                        {
                            IDOrdenCompra = nuevoRegistro,
                            IDConcepto = c.IDConcepto,
                            Cantidad = c.Cantidad,
                            Costo = c.Precio,
                            CantidadPedida = 0,
                            Descuento = 0,
                            Importe = importe,
                            IVA = concepto.AplicaIVA,
                            ImporteIva = IVA,
                            ImporteTotal = importeT,
                            Nota = c.Nota,
                            Suministro = 0,
                            Status = "Inactivo",
                            IDDetExterna = 0,
                            IDAlmacen = IDAlmacen



                        };

                        //listaresultado.Add(elementoSelect);
                        await _repositoriodetordencompra.CrearAsync(elementoSelect);
                        await _repositorioCarritoC.EliminarAsync(c.IDCarrito);
                        //agregar al kardex si ctrl inventario
                        try
                        {
                            if (concepto.CtrlInventario)
                            {
                                var rutaDetalle = await _repositoriodetordencompra.ObtenerListado(nuevoRegistro);

                                foreach (detordencompra d in rutaDetalle)
                                {
                                    decimal existencia = 0;
                                    decimal apartado = 0;
                                    decimal porllegar = 0;
                                    var inventario = await _repositorioInventario.ObtenerPorConceptoAlmacen(c.IDConcepto, d.IDAlmacen);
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

                                        Fecha = DateTime.Now,
                                        IDConcepto = d.IDConcepto,
                                        Accion = "Creación OCompra",
                                        Cantidad = d.Cantidad,
                                        Documento = "Orden de Compra",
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
                    var enc = await _repositorioencordencompra.ObtenerDetalle(nuevoRegistro);
                    enc.Total = sumaimporteT;
                    enc.Subtotal = sumaimporte;
                    enc.IVA = sumaimporteIVA;
                    await _repositorioencordencompra.ModificarAsync(enc);
                   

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
                return View(modeloencordencompra);
            }
        }


        public async Task<IActionResult> Detalles(int id)
        {
            var enc = await _repositorioencordencompra.VObtenerDetalle(id);

            var rutaDetalle = await _repositorioencordencompra.VObtenerDetalleAsync(id);
            ViewBag.DetOrden = rutaDetalle;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var totales = await _repositorioTotales.ObtenerTotalesCarrito(userId);
            ViewBag.sumatoria = totales;

            return View(enc);
        }



        //CREAR DESDE REQUI
        public async Task<IActionResult> CrearOC(int id)
        {
            var enc = await _repositoriorequisicion.ObtenerDetalle(id);
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(enc.IDProveedor);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);


            var detalleRequi = await _repositoriodetrequisicion.ObtenerListado(id);

            foreach (Detrequisicion d in detalleRequi)
            {
                var rutaDetalleC = await _repositorioCarritoR.ObtenerDetalleCarritoR(userId, d.IDDetRequisicion);

                if (rutaDetalleC==null)
                {
                    CarritoRequi carrito = new CarritoRequi
                    {

                        IDRequisicion = d.IDRequisicion,
                        IDConcepto = d.IDConcepto,
                        Cantidad = d.Cantidad,
                        Costo = d.Costo,

                        Importe = (d.Cantidad * d.Importe),
                        Nota = d.Nota,
                        Usuario = userId,
                        IDDetExterna = d.IDDetRequisicion
                    };

                    await _repositorioCarritoR.CrearAsync(carrito);

                }
               
            }


            encordencompra orden = new encordencompra();
            orden.Fecha = DateTime.Now;
            orden.Observacion = enc.Observacion;
            orden.IDProveedor = enc.IDProveedor;
            orden.IDMetodoPago = enc.IDMetodoPago;
            orden.IDFormaPago = enc.IDFormaPago;
            orden.IDCondicionesPago = enc.IDCondicionesPago;
            orden.IDUsoCFDI= enc.IDUsoCFDI;
            


            // Obtener los conceptos desde el repositorio de carrito
            var conceptosCarrito = await _repositorioCarritoR.ObtenerListadoV(userId);
            ViewBag.Carrito = conceptosCarrito;


            IEnumerable<SelectListItem> listado = await _repositorioProveedores.GetComboProveedores(enc.IDProveedor);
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

            var totales = await _repositorioTotales.ObtenerTotalesCarritoR(userId);
            ViewBag.sumatoria = totales;

            return View(orden);
        }



        [HttpPost]
        public async Task<IActionResult> CrearOC(encordencompra modeloencordencompra)
        {
            
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            modeloencordencompra.Fecha = DateTime.Now;
            modeloencordencompra.Status = "Inactivo";
            modeloencordencompra.UserID = userId;
            modeloencordencompra.Ticket = "";
            if (modeloencordencompra.Observacion == null)
            {
                modeloencordencompra.Observacion = "";

            }
            if (modeloencordencompra.Entregaren == null)
            {
                modeloencordencompra.Entregaren = "";

            }
            int folio = 0;
            string serie = "A";
            int IDFolio = 0;
            try // obtener folio y serie de la tabla folicompras
            {
                var listadofolio = await _repositorioFolioCompras.ObtenerListado();

                // Filtrar por la serie "A"
                var folioCompra = listadofolio.FirstOrDefault(s => s.Serie == serie);

                // Si existe algún resultado, asignar el folio
                if (folioCompra != null)
                {
                    folio = folioCompra.Folio;
                    IDFolio = folioCompra.ID;
                    // Asumiendo que existe una propiedad Folio
                }
            }
            catch (Exception e)
            {
                // Manejo de la excepción
            }
            modeloencordencompra.Numero = folio + 1;
            modeloencordencompra.Serie = serie;
            try
            {
                // Inserta el encabezado y obtiene el ID del encabezado recién insertado

                var nuevoRegistro = await _repositorioencordencompra.CrearAsync(modeloencordencompra);
                //actualizar folio
                var foliosL = await _repositorioFolioCompras.ObtenerDetalleAsync(IDFolio);
                foliosL.Folio = modeloencordencompra.Numero;

                await _repositorioFolioCompras.ModificarAsync(foliosL);



                // Insertar detalles
                try
                {

                    List<detordencompra> listaresultado = new List<detordencompra>();

                    var listadoCarrito = await _repositorioCarritoR.ObtenerListado(userId);
                    decimal sumaimporte = 0;
                    decimal sumaimporteIVA = 0;
                    decimal sumaimporteT = 0;
                    int IDRequisicion = 0;
                    foreach (CarritoRequi c in listadoCarrito)
                    {
                        IDRequisicion = c.IDRequisicion;
                        var concepto = await _repositorioConceptos.ObtenerDetalleAsync(c.IDConcepto);
                        var detrequi = await _repositoriodetrequisicion.ObtenerDetalleAsync(c.IDDetExterna);

                        decimal importe = (c.Cantidad * c.Costo);
                        decimal IVA = 0;
                        decimal importeT = (c.Cantidad * c.Costo);
                        if (concepto.AplicaIVA)
                        {
                            IVA = importe * 0.16M;
                            importeT = importe + IVA;
                        }

                        sumaimporte += (c.Cantidad * c.Costo);
                        sumaimporteIVA += IVA;
                        sumaimporteT += importeT;
                        detordencompra elementoSelect = new detordencompra
                        {
                            IDOrdenCompra = nuevoRegistro,
                            IDConcepto = c.IDConcepto,
                            Cantidad = c.Cantidad,
                            Costo = c.Costo,
                            CantidadPedida = c.Cantidad,
                            Descuento = 0,
                            Importe = importe,
                            IVA = concepto.AplicaIVA,
                            ImporteIva = IVA,
                            ImporteTotal = importeT,
                            Nota = c.Nota,
                            Suministro = 0,
                            Status = "Inactivo",
                            IDDetExterna = c.IDDetExterna,
                            IDAlmacen = detrequi.IDAlmacen

                        };

                        //listaresultado.Add(elementoSelect);
                        await _repositoriodetordencompra.CrearAsync(elementoSelect);
                        await _repositorioCarritoR.EliminarAsync(c.IDCarrito);
                        try
                        {
                            if (concepto.CtrlInventario)
                            {
                                var rutaDetalle = await _repositoriodetordencompra.ObtenerListado(nuevoRegistro);

                                foreach (detordencompra d in rutaDetalle)
                                {
                                    decimal existencia = 0;
                                    decimal apartado = 0;
                                    decimal porllegar = 0;
                                    var inventario = await _repositorioInventario.ObtenerPorConceptoAlmacen(c.IDConcepto, d.IDAlmacen);
                                    //crear o editar el Inventario
                                    try
                                    {

                                        if (inventario != null)
                                        {
                                            existencia = inventario.Existencia;
                                            apartado = inventario.Apartado;
                                            porllegar = inventario.PorLlegar;
                                        }
                                        if (inventario != null) // modificar inventario
                                        {
                                            existencia = inventario.Existencia;

                                            inventario.PorLlegar = inventario.PorLlegar + d.Cantidad;
                                            await _repositorioInventario.Actualizar(inventario);


                                        }
                                        else//crear inventario
                                        {
                                            InventarioAlmacen inventarioAlmacen = new InventarioAlmacen
                                            {

                                                IDConcepto = d.IDConcepto,
                                                IDAlmacen =d.IDAlmacen,
                                                Existencia = 0,
                                                PorLlegar = d.Cantidad,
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

                                        Fecha = DateTime.Now,
                                        IDConcepto = d.IDConcepto,
                                        Accion = "Creación Orden Compra",
                                        Cantidad = d.Cantidad,
                                        Documento = "Orden Compra",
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
                    var enc = await _repositorioencordencompra.ObtenerDetalle(nuevoRegistro);
                    enc.Total = sumaimporteT;
                    enc.Subtotal = sumaimporte;
                    enc.IVA = sumaimporteIVA;
                    await _repositorioencordencompra.ModificarAsync(enc);
                    var encRequi = await _repositoriorequisicion.ObtenerDetalle(IDRequisicion);
                    encRequi.Status = "Finalizado";
                    await _repositoriorequisicion.ModificarAsync(encRequi);

                    //insertar a tbla elementosOC
                    try
                    {
                        var detorden = await _repositoriodetordencompra.ObtenerListado(nuevoRegistro);

                        foreach (var item in detorden)
                        {
                            var detrequi = await _repositoriodetrequisicion.ObtenerDetalleAsync(item.IDDetExterna);
                            elementosoc elementosoc = new elementosoc
                            {
                                iddetordencompra=item.IDDetOrdenCompra,
                                iddetrequisicion=item.IDDetExterna,
                                idordencompra=item.IDOrdenCompra,
                                idrequisicion=detrequi.IDRequisicion
                            };
                            await _repositorioElementosOC.CrearAsync(elementosoc);
                        }
                    }
                    catch (Exception )
                    {

                    }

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
                return View(modeloencordencompra);
            }
        }


        //CREAR OC DESDE  VARIAS REQUI
        public async Task<IActionResult> CrearOCV(int IDRequisicion=0)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
           
            encordencompra orden = new encordencompra();

           
            if (IDRequisicion!=0)
            {
               

                //generar condicion de que si es distinto proveedor no dejar ingresar

                var enc = await _repositoriorequisicion.ObtenerDetalle(IDRequisicion);

                var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(enc.IDProveedor);

                IEnumerable<SelectListItem> listado = await _repositorioProveedores.GetComboProveedores(enc.IDProveedor);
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

                
                orden.Fecha = DateTime.Now;
                orden.Observacion = "";
                orden.IDProveedor = enc.IDProveedor;
                orden.IDMetodoPago = enc.IDMetodoPago;
                orden.IDFormaPago = enc.IDFormaPago;
                orden.IDCondicionesPago = enc.IDCondicionesPago;
                orden.IDUsoCFDI = enc.IDUsoCFDI;

                var detalleRequi = await _repositoriodetrequisicion.ObtenerListado(IDRequisicion);

                foreach (Detrequisicion d in detalleRequi)
                {
                    bool existeR = false;
                    var idcarritoR = await _repositorioCarritoR.ObtenerDetalleCarritoR(userId, d.IDDetRequisicion);
                    if (idcarritoR!=null)
                    {
                        existeR = true;

                    }

                    var rutaDetalleC = await _repositorioCarritoR.ObtenerDetalleCarritoR(userId, d.IDDetRequisicion);

                    if (rutaDetalleC == null)
                    {
                        CarritoRequi carrito = new CarritoRequi
                        {

                            IDRequisicion = d.IDRequisicion,
                            IDConcepto = d.IDConcepto,
                            Cantidad = d.Cantidad,
                            Costo = d.Costo,
                            Importe = (d.Cantidad * d.Importe),
                            Nota = d.Nota,
                            Usuario = userId,
                            IDDetExterna = d.IDDetRequisicion
                        };

                        if (!existeR)
                        {
                            await _repositorioCarritoR.CrearRequi(carrito);

                        }

                    }

                }
                

            }
            else
            {

                //eliminar datos carrito
                await _repositorioCarritoR.EliminarPartidas(userId);

              

                //IEnumerable<SelectListItem> listado = await _repositorioProveedores.GetComboProveedores();
                //ViewBag.Proveedores = listado;
                //ViewData["Proveedores"] = listado;

                //IEnumerable<CMetodopago> listadoMP = await _repositorioMetodoPago.ObtenerListado();
                //ViewBag.Metodopago = listadoMP;

                //IEnumerable<CCondicionesPago> listadoCP = await _repositorioCondicionesPago.ObtenerListado();

                //ViewBag.CondicionesPago = listadoCP;

                //IEnumerable<CFormapago> listadoFP = await _repositorioFormaPago.ObtenerListado();
                //ViewBag.FormaPago = listadoFP;

                //IEnumerable<CUsocfdi> listadoUCFDI = await _repositorioUsoCFDI.ObtenerListado();
                //ViewBag.UsoCFDI = listadoUCFDI;

                //orden.Fecha = DateTime.Now;
                //orden.Observacion = "";

             

              
                
              
           
            }
            var conceptosCarrito = await _repositorioCarritoR.ObtenerListadoV(userId);
            ViewBag.Carrito = conceptosCarrito;
            var totales = await _repositorioTotales.ObtenerTotalesCarritoR(userId);
            ViewBag.sumatoria = totales;

            var carritoR = await _repositorioCarritoR.ObtenerListado(userId);

           
            ViewBag.Cuenta = carritoR.Count();
            return View(orden);

        }



        [HttpPost]
        public async Task<IActionResult> CrearOCV(encordencompra modeloencordencompra)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            modeloencordencompra.Fecha = DateTime.Now;
            modeloencordencompra.Status = "Inactivo";
            modeloencordencompra.UserID = userId;
            modeloencordencompra.Ticket = "";
            if (modeloencordencompra.Observacion == null)
            {
                modeloencordencompra.Observacion = "";

            }
            if (modeloencordencompra.Entregaren == null)
            {
                modeloencordencompra.Entregaren = "";

            }
            int folio = 0;
            string serie = "A";
            int IDFolio = 0;
            try // obtener folio y serie de la tabla folicompras
            {
                var listadofolio = await _repositorioFolioCompras.ObtenerListado();

                // Filtrar por la serie "A"
                var folioCompra = listadofolio.FirstOrDefault(s => s.Serie == serie);

                // Si existe algún resultado, asignar el folio
                if (folioCompra != null)
                {
                    folio = folioCompra.Folio;
                    IDFolio = folioCompra.ID;
                    // Asumiendo que existe una propiedad Folio
                }
            }
            catch (Exception e)
            {
                // Manejo de la excepción
            }
            modeloencordencompra.Numero = folio+1;
            modeloencordencompra.Serie = serie;
            try
            {
                // Inserta el encabezado y obtiene el ID del encabezado recién insertado

                var nuevoRegistro = await _repositorioencordencompra.CrearAsync(modeloencordencompra);
                //actualizar folio
                var foliosL = await _repositorioFolioCompras.ObtenerDetalleAsync(IDFolio);
                foliosL.Folio = modeloencordencompra.Numero;

                await _repositorioFolioCompras.ModificarAsync(foliosL);


                // Insertar detalles
                try
                {
                    List<detordencompra> listaresultado = new List<detordencompra>();
                    var listadoCarrito = await _repositorioCarritoR.ObtenerListado(userId);

                    // Agrupar por IDConcepto y sumar las cantidades
                    var carritoAgrupado = listadoCarrito
                        .GroupBy(c => c.IDConcepto)
                        .Select(g => new
                        {
                            IDConcepto = g.Key,
                            CantidadTotal = g.Sum(c => c.Cantidad),
                            ConceptoDetalles = g.First() // Tomamos cualquier otro detalle adicional del primer elemento del grupo
                        })
                        .ToList();

                    decimal sumaimporte = 0;
                    decimal sumaimporteIVA = 0;
                    decimal sumaimporteT = 0;
                    int IDRequisicion = 0;

                    foreach (var grupo in carritoAgrupado)
                    {
                        IDRequisicion = grupo.ConceptoDetalles.IDRequisicion;
                        var concepto = await _repositorioConceptos.ObtenerDetalleAsync(grupo.IDConcepto);
                        var detrequi = await _repositoriodetrequisicion.ObtenerDetalleAsync(grupo.ConceptoDetalles.IDDetExterna);

                        decimal importe = (grupo.CantidadTotal * grupo.ConceptoDetalles.Costo);
                        decimal IVA = 0;
                        decimal importeT = (grupo.CantidadTotal * grupo.ConceptoDetalles.Costo);
                        if (concepto.AplicaIVA)
                        {
                            IVA = importe * 0.16M;
                            importeT = importe + IVA;
                        }

                        sumaimporte += importe;
                        sumaimporteIVA += IVA;
                        sumaimporteT += importeT;

                        detordencompra elementoSelect = new detordencompra
                        {
                            IDOrdenCompra = nuevoRegistro,
                            IDConcepto = grupo.IDConcepto,
                            Cantidad = grupo.CantidadTotal, // Suma de cantidades
                            Costo = grupo.ConceptoDetalles.Costo,
                            CantidadPedida = grupo.CantidadTotal,
                            Descuento = 0,
                            Importe = importe,
                            IVA = concepto.AplicaIVA,
                            ImporteIva = IVA,
                            ImporteTotal = importeT,
                            Nota = grupo.ConceptoDetalles.Nota,
                            Suministro = 0,
                            Status = "Inactivo",
                            IDDetExterna = 0,
                            IDAlmacen = detrequi.IDAlmacen
                        };

                        var IDDetOc = await _repositoriodetordencompra.CrearAsync(elementoSelect);
                        await _repositorioCarritoR.EliminarAsync(grupo.ConceptoDetalles.IDCarrito);

                        // Insertar el registro en elementosoc como antes
                        elementosoc elementosoc = new elementosoc
                        {
                            iddetordencompra = IDDetOc,
                            iddetrequisicion = detrequi.IDDetRequisicion,
                            idordencompra = nuevoRegistro,
                            idrequisicion = detrequi.IDRequisicion
                        };
                        await _repositorioElementosOC.CrearAsync(elementosoc);
                    }

                    // Actualizar encabezado de la orden de compra y requisición
                    var enc = await _repositorioencordencompra.ObtenerDetalle(nuevoRegistro);
                    enc.Total = sumaimporteT;
                    enc.Subtotal = sumaimporte;
                    enc.IVA = sumaimporteIVA;
                    await _repositorioencordencompra.ModificarAsync(enc);

                    var encRequi = await _repositoriorequisicion.ObtenerDetalle(IDRequisicion);
                    encRequi.Status = "Finalizado";
                    await _repositoriorequisicion.ModificarAsync(encRequi);
                }
                catch (Exception e)
                {
                    // Manejo de errores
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
                return View(modeloencordencompra);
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


        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == 0)
            {
                return Json(new { success = false, message = "El ID no es válido." });
            }

            try
            {
                // Obtenemos el detalle del carrito basado en el ID
                var carrito = await _repositorioCarritoC.ObtenerDetalleAsync(id);
                if (carrito == null)
                {
                    return Json(new { success = false, message = "El carrito no existe." });
                }

                // Eliminamos el carrito
                await _repositorioCarritoC.EliminarAsync(id);

                return Json(new { success = true, message = "El carrito ha sido eliminado exitosamente." });
            }
            catch (Exception ex)
            {
             
                return Json(new { success = false, message = $"Error al eliminar el carrito: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return Json(new { success = false, message = "El ID no es válido." });
            }

            try
            {
                // Obtenemos el detalle del carrito basado en el ID
                var carrito = await _repositorioCarritoR.ObtenerDetalleAsync(id);
                if (carrito == null)
                {
                    return Json(new { success = false, message = "El carrito no existe." });
                }

                // Eliminamos el carrito
                await _repositorioCarritoR.EliminarAsync(id);

                return Json(new { success = true, message = "El carrito ha sido eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                
                return Json(new { success = false, message = $"Error al eliminar el carrito: {ex.Message}" });
            }
        }

        public async Task<IActionResult> Cancelar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var ordenCompra = await _repositorioencordencompra.ObtenerDetalleAsync(id);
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
                var ordenCompra = await _repositorioencordencompra.ObtenerDetalleAsync(id);
                if (ordenCompra == null)
                {
                    return NotFound();
                }

                // Obtener los detalles de la orden de compra
                var detrequi = await _repositoriodetordencompra.ObtenerListado(id);
                foreach (detordencompra d in detrequi)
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
                                Fecha = DateTime.Now,
                                IDConcepto = d.IDConcepto,
                                Accion = "Cancelación O.Compra",
                                Cantidad = d.Cantidad,
                                Documento = "O.Compra",
                                NoDocumento = d.IDOrdenCompra,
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
                    documento = "Orden de Compra", // tipo de documento correspondiente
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






        [HttpPost("autorizar/{id}")]
        public async Task<IActionResult> Autorizar(int id)
        {
            try
            {
                var orden = await _repositorioencordencompra.ObtenerOrdenPorIdAsync(id);
                //agregar al kardex si ctrl inventario
                var rutaDetalle = await _repositoriodetordencompra.ObtenerListado(id);

                foreach (detordencompra d in rutaDetalle)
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

                                    Fecha = DateTime.Now,
                                    IDConcepto = d.IDConcepto,
                                    Accion = "Creación OCompra",
                                    Cantidad = d.Cantidad,
                                    Documento = "Orden de Compra",
                                    NoDocumento = d.IDOrdenCompra,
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
                    return NotFound("Orden de compra no encontrada.");
                }

                await _repositorioencordencompra.AutorizarOrdenCompraAsync(id);
                return RedirectToAction("Index"); 
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                ModelState.AddModelError("", $"Error al autorizar la orden de compra: {ex.Message}");
                return View("Error");
            }
        }


        public async Task<IActionResult> CrearRequi()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CrearRequi(CarritoRequi modeloCarritoRequi)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloCarritoRequi);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _repositorioCarritoR.CrearAsync(modeloCarritoRequi);

            return RedirectToAction("Index");
        }






        public async Task<IActionResult> GenerarReportePDFOrdenCompra(int id)
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<Vencordencompra> enumerableCompra = await _repositorioencordencompra.ObtenerListadoV();
            List<Vencordencompra> listadoCompra = enumerableCompra
                .Where(r => r.IDOrdenCompra == id)  // Filtrar por el ID de la requisición
                .ToList();
            if (listadoCompra == null || !listadoCompra.Any())
            {
                return NotFound($"No se encontró la Orden Compra con ID {id}");
            }

            // Obtener los detalles específicos de la Orden Compra actual (ID)
            IEnumerable<vdetordencompra> enumerableDetalles = await _repositorioencordencompra.VObtenerDetalleAsync(id);
            List<vdetordencompra> detallesCompra = enumerableDetalles.ToList();

            if (detallesCompra == null || !detallesCompra.Any())
            {
                return NotFound($"No se encontraron detalles para la Orden Compra con ID {id}");
            }

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfOrdenCompra(listadoCompra, detallesCompra);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteOrdenCompra.pdf");
        }





        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var compraVista = await _repositorioencordencompra.ObtenerListadoV();
                var stream = await _repositorioencordencompra.GenerarCatalogoExcelAsync(compraVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_OrdenCompra.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Orden Compra en Excel: {ex.Message}";
                return View("Error");
            }
        }


    }

}



