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
using AQUA_CORE.Servicios.Cfdi;
using AQUA_CORE.Models.Cfdi;
using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Text;
using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.Padron;


namespace AQUA_CORE.Controllers.Cfdi
{
    public class FacturaProvController : Controller
    {
        private readonly IRepositorioFacturaProv _facturaRepositorio;
        private readonly IRepositorioProveedores _repositorioProveedores;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioMoneda _repositorioMoneda;
        private readonly ArchivoUtilidad _archivoUtilidad;
        private readonly IRepositorioMotivosRechazo _repositorioMotivosRechazo;

        public FacturaProvController(IRepositorioFacturaProv facturaRepositorio, IRepositorioProveedores repositorioProveedores, 
            IRepositorioMetodoPago repositorioMetodoPago, IRepositorioFormaPago repositorioFormaPago, IRepositorioMoneda repositorioMoneda, 
            ArchivoUtilidad archivoUtilidad, IRepositorioMotivosRechazo repositorioMotivosRechazo)
        {
            _facturaRepositorio = facturaRepositorio;
            _repositorioProveedores = repositorioProveedores;
            _repositorioMetodoPago = repositorioMetodoPago;
            _repositorioFormaPago = repositorioFormaPago;
            _repositorioMoneda = repositorioMoneda;
            _archivoUtilidad = archivoUtilidad;
            _repositorioMotivosRechazo = repositorioMotivosRechazo;
        }

        public ActionResult Index(string Numero, string ProveedorFac, string ClieFac, string sortOrder, string currentFilter, int? page, int? PageSize, string searchString, string FacPag, string ticket, int idProveedor = 0, string Estado = "A")
        {
            // Inicializar los filtros y valores de listas desplegables
            var FacPagLst = new List<SelectListItem>
    {
        new SelectListItem { Text = "Pagada", Value = "SI" },
        new SelectListItem { Text = "NoPagada", Value = "NO" },
        new SelectListItem { Text = "Sin Revisión", Value = "SR" }
    };
            ViewBag.FacPag = new SelectList(FacPagLst, "Value", "Text", FacPag);

            var EstadoLst = new List<SelectListItem>
    {
        new SelectListItem { Text = "Cancelada", Value = "C" },
        new SelectListItem { Text = "Activas", Value = "A" }
    };
            ViewBag.Estado = new SelectList(EstadoLst, "Value", "Text", Estado);

            // Obtener Proveedores
            var proveedores = _facturaRepositorio.ObtenerProveedores();
            var li = new List<SelectListItem>
    {
        new SelectListItem { Text = "--Selecciona Proveedor--", Value = "0" }
    };
            li.AddRange(proveedores.Select(p => new SelectListItem { Text = p.Empresa, Value = p.IDProveedor.ToString() }));
            ViewBag.ProveedorSeleccionado = idProveedor;
            ViewBag.proveedor = li;

            // Construcción de consulta SQL según los filtros
            string Filtro = string.Empty;
            if (!String.IsNullOrEmpty(Numero))
            {
                Filtro += " and Numero='" + Numero + "'";
            }
            if (idProveedor != 0)
            {
                Filtro += " and idProveedor=" + idProveedor;
            }
            if (!String.IsNullOrEmpty(ProveedorFac))
            {
                Filtro += " and Nombre_Proveedor like '" + ProveedorFac + "%'";
            }
            if (FacPag != "Todas")
            {
                Filtro += FacPag == "SI" ? " and pagada=1" : " and pagada=0";
            }
            if (Estado != "Todos")
            {
                Filtro += Estado == "C" ? " and Estado='C'" : " and Estado='A'";
            }

            // Obtener total de elementos
            string ConsultaSql = "select * from VEncFacturaProvSaldo where 1=1 " + Filtro;
            var elementos = _facturaRepositorio.ObtenerFacturas(ConsultaSql);

            // Sumar totales para el resumen
            string ConsultaSqlResumen = "select Moneda as MonedaOrigen, (SUM(Subtotal)) as Subtotal, (SUM(IVA)) as IVA, (SUM(Total)) as Total, (SUM(Total * TC)) as TotalenPesos from VEncFacturaProvSaldo where 1=1 " + Filtro + " group by Moneda";
            ViewBag.sumatoria = _facturaRepositorio.ObtenerResumen(ConsultaSqlResumen);

            // Paginación
            int pageNumber = page ?? 1;
            int pageSize = PageSize ?? 25;
            ViewBag.psize = pageSize;

            // Calcular total de elementos después de aplicar los filtros
            int totalCount = elementos.Count(); // Total de elementos para paginación
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize); // Número total de páginas
            ViewBag.CurrentPage = pageNumber;
            ViewBag.CurrentFilter = searchString;

            // Aplicar paginación
            var elementosPag = elementos.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            return View(elementosPag);
        }




        public async Task<IActionResult> Crear()
        {
            // Obtener fecha actual
            string fecha = DateTime.Now.ToString("yyyyMMdd");
            ViewBag.fecha = fecha;

            // Obtener ID del país (México) usando repositorio
            var idpais = await _repositorioProveedores.ObtenerIDPaisAsync("MEX");

            // Obtener lista de proveedores que no pertenecen a México usando el repositorio
            var proveedores = await _repositorioProveedores.ObtenerProveedoresPorPaisAsync(idpais);
            ViewBag.idproveedor = proveedores.Select(p => new
            {
                Text = p.Empresa,
                Value = p.IDProveedor.ToString()
            }).ToList();

            // Obtener listado de monedas
            IEnumerable<CMonedum> listadoMN = await _repositorioMoneda.ObtenerListadoAsync();
            ViewBag.Metodopago = listadoMN;

            // Obtener listado de métodos de pago
            IEnumerable<CMetodopago> listadoMP = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.Metodopago = listadoMP;


            // Obtener listado de formas de pago
            IEnumerable<CFormapago> listadoFP = await _repositorioFormaPago.ObtenerListado();
            ViewBag.Formapago = listadoFP;

            // Retornar la vista con los datos
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(encfacturaprov modeloFactura)
        {
            try
            {
                // Obtener datos adicionales mediante consultas SQL usando repositorios 
                ClsDatoString nombreProveedor = await _repositorioProveedores.ObtenerNombreProveedorAsync(modeloFactura.IDProveedor);
                modeloFactura.Nombre_Proveedor = nombreProveedor.Dato;

                ClsDatoString claveMoneda = await _repositorioMoneda.ObtenerClaveMonedaAsync(modeloFactura.IDMoneda);
                modeloFactura.Moneda = claveMoneda.Dato;

                string mp = modeloFactura.Metododepago;
                ClsDatoString metodoPago = await _repositorioMetodoPago.ObtenerClaveMetodoPagoAsync(mp);
                modeloFactura.Metododepago = metodoPago.Dato;

                string fp = modeloFactura.Formadepago;
                ClsDatoString formaPago = await _repositorioFormaPago.ObtenerClaveFormaPagoAsync(fp);
                modeloFactura.Formadepago = formaPago.Dato;

                modeloFactura.Estado = "A";
                modeloFactura.pagada = false;
                modeloFactura.FechaVencimiento = modeloFactura.Fecha;
                modeloFactura.FechaRevision = modeloFactura.Fecha;

                // Llamar al repositorio para insertar los datos de factura
                await _facturaRepositorio.CrearAsync(modeloFactura);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Manejo de error: recargar los datos necesarios para la vista
              
                IEnumerable<Proveedor> listadoP = await _repositorioProveedores.ObtenerListado();
                ViewBag.Metodopago = listadoP;

                //var monedas = await _repositorioMonedas.ObtenerMonedasAsync();
                //ViewBag.idmoneda = new SelectList(monedas, "IDMoneda", "ClaveMoneda");
                IEnumerable<CMonedum> listadoMN = await _repositorioMoneda.ObtenerListadoAsync();
                ViewBag.Metodopago = listadoMN;

                IEnumerable<CMetodopago> listadoMP = await _repositorioMetodoPago.ObtenerListado();
                ViewBag.Metodopago = listadoMP;

                IEnumerable<CFormapago> listadoFP = await _repositorioFormaPago.ObtenerListado();
                ViewBag.Formapago = listadoFP;

                

                // Agregar el error al estado del modelo para mostrarlo en la vista
                ModelState.AddModelError(string.Empty, $"Error al crear la factura: {ex.Message}");
                return View(modeloFactura);
            }
        }




        // GET: CargarFacturaContrato
        public IActionResult CargarFacturaContrato(int id)
        {
            return View(id);
        }

        // POST: CargarFacturaContrato
        [HttpPost]
        public async Task<IActionResult> CargarFacturaContrato(int id, int contrato)
        {
            try
            {
                var facturaProveedor = await _facturaRepositorio.ObtenerFacturaProveedorAsync(id);
                if (facturaProveedor != null)
                {
                    await _facturaRepositorio.InsertarContratoVsFacturaAsync(id, contrato, facturaProveedor.IDProveedor);
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Factura no encontrada.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al insertar: {ex.Message}");
            }

            return View(id);
        }




        // GET: CargarFacturaLicitacion
        public IActionResult CargarFacturaLicitacion(int id)
        {
            return View(id);
        }

        // POST: CargarFacturaLicitacion
        [HttpPost]
        public async Task<IActionResult> CargarFacturaLicitacion(int id, int licitacion)
        {
            try
            {
                var facturaProveedor = await _facturaRepositorio.ObtenerFacturaProveedorAsync(id);
                if (facturaProveedor != null)
                {
                    await _facturaRepositorio.InsertarFacturaLicitacionAsync(id, licitacion, facturaProveedor.IDProveedor);
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Factura no encontrada.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al insertar: {ex.Message}");
            }

            return View(id);
        }

        public async Task<IActionResult> Edit(int id)
        {
            // Obtener los datos del contrato (usuario)
            var contrato = await _facturaRepositorio.ObtenerDetalleAsync(id);

            if (contrato == null)
            {
                return NotFound();
            }

            //// Obtener los datos adicionales para las listas desplegables
            //ViewBag.IDCalle = await _repositoriocalle.ObtenerListado();
            //ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            //ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            //ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            //ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            //ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            //ViewBag.IDTarifa = await _repositorioTarifa.ObtenerListado();
            //ViewBag.IDGiro = await _repositorioGiro.ObtenerListado();
            //ViewBag.IDMatcalle = await _repositorioMCalle.ObtenerListado();
            //ViewBag.IDMatbanqueta = await _RepositorioMBanqueta.ObtenerListado();
            //ViewBag.IDMattoma = await _repositorioMToma.ObtenerListado();

            //ViewBag.id_EstadoPredio = await _repositorioestadopredio.ObtenerListado();


            return View(contrato);
        }

        // POST: ListadoContrato/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Usuario contrato)
        {
            // Obtener las listas desplegables
            //ViewBag.IDCalle = await _repositoriocalle.ObtenerListado();
            //ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            //ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            //ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            //ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            //ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            //ViewBag.IDTarifa = await _repositorioTarifa.ObtenerListado();
            //ViewBag.IDGiro = await _repositorioGiro.ObtenerListado();
            //ViewBag.IDMatcalle = await _repositorioMCalle.ObtenerListado();
            //ViewBag.IDMatbanqueta = await _RepositorioMBanqueta.ObtenerListado();
            //ViewBag.IDMattoma = await _repositorioMToma.ObtenerListado();

            //// Establecer el estado del contrato
            //// contrato.IDEstadotoma = 1;

            //// Modificar los datos del contrato
            //await _repositorioUsuario.ModificarAsync(contrato);

            // Redirigir al índice después de la modificación
            return RedirectToAction("Index");
        }

        //DETALLLES
        public async Task<IActionResult> Detalles(int idFactura)
        {
            var factura = await _facturaRepositorio.ObtenerDetalleAsync(idFactura);
            if (factura == null)
            {
                return NotFound();
            }
            return View(factura);
        }


   
        public async Task<IActionResult> GuardarFacturaEnArchivo(string contenido, string rutaArchivo)
        {
            try
            {
                await _archivoUtilidad.EscribeEnArchivoAsync(contenido, rutaArchivo);
                return Ok("Archivo guardado exitosamente.");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return BadRequest($"Error al guardar el archivo: {ex.Message}");
            }
        }



        public ActionResult MotivoRechazo(int id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> MotivoRechazo(int id, motivosrechazo rechazo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    rechazo.IDFactura = id; // Asignar el ID de la factura
                    rechazo.FechaRechazo = DateTime.Now;

                    await _repositorioMotivosRechazo.CrearAsync(rechazo);
                    return RedirectToAction("Index");
                }
                catch (Exception err)
                {
                    // Manejo de errores (opcional: puedes registrar el error)
                    ModelState.AddModelError("", "Ocurrió un error al procesar la solicitud.");
                }
            }
            return View(rechazo);
        }



    }
}
