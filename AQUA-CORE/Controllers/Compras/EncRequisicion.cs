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

namespace AQUA_CORE.Controllers
{
    public class EncRequisicionController : Controller
    {
        private readonly IRepositorioProveedores _repositorioProveedor;
        private readonly IRepositorioEncrequisicion _repositoriorequisicion;
        private readonly IRepositorioCarritoC _repositorioCarritoC;
        private readonly IRepositorioDetrequisicion _repositorioDetrequisicion;
        private readonly IRepositorioProveedores _repositorioProveedores;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;

        public EncRequisicionController(IRepositorioProveedores repositorioProveedor, IRepositorioEncrequisicion Repositoriorequisicion, IRepositorioDetrequisicion repositorioDetrequisicion,
            IRepositorioCarritoC RepositorioCarritoC, IRepositorioProveedores RepositorioProveedores, IRepositorioMetodoPago RepositorioMetodoPago,
            IRepositorioCondicionesPago RepositorioCondicionesPago, IRepositorioFormaPago RepositorioFormaPago, IRepositorioUsoCFDI repositorioUsoCFDI)
        {
            _repositorioProveedor = repositorioProveedor;
            this._repositoriorequisicion = Repositoriorequisicion;
            this._repositorioCarritoC = RepositorioCarritoC;
            this._repositorioDetrequisicion = repositorioDetrequisicion;
            this._repositorioProveedores = RepositorioProveedores;
            this._repositorioMetodoPago = RepositorioMetodoPago;
            this._repositorioCondicionesPago = RepositorioCondicionesPago;
            this._repositorioFormaPago = RepositorioFormaPago;
            this._repositorioUsoCFDI = repositorioUsoCFDI;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositoriorequisicion.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDRequisicion).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear(int IDProveedor)
        {
            var proveedor = await _repositorioProveedor.ObtenerDetalleAsync(IDProveedor);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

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
           
            ///hacer com,bo para metodo de pago
            ///combo de condiciones de pago
            ///combo forma de pago
            ///comno de uso cfdi
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(Encrequisicion modeloEncrequisicion )
        {

            modeloEncrequisicion.Fecha = DateTime.Now;
            modeloEncrequisicion.Status = "Activo";

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                // Inserta el encabezado y obtiene el ID del encabezado recién insertado

                var nuevoRegistro = await _repositoriorequisicion.CrearAsync(modeloEncrequisicion);

                // Insertar detalles
                try
                {
                    
                    List<Detrequisicion> listaresultado = new List<Detrequisicion>();

                    var listadoCarrito = await _repositorioCarritoC.ObtenerListado(userId);

                    foreach (CarritoC c in listadoCarrito)
                    {
                        Detrequisicion elementoSelect = new Detrequisicion
                        {
                            IDRequisicion = nuevoRegistro,
                            IDConcepto = c.IDConcepto,
                            Cantidad = c.Cantidad,
                            Costo = c.Precio,
                            Descuento = 0,
                            Importe = (c.Cantidad * c.Precio),
                            IVA = false,
                            ImporteIVA = 0,
                            ImporteTotal = (c.Cantidad * c.Precio),
                            Nota = c.Nota,
                            IDRubro = 0,
                            Suministro = 0,
                            Status = "Activo",
                            Rubro = " "



                        };

                        //listaresultado.Add(elementoSelect);
                        await _repositorioDetrequisicion.CrearAsync(elementoSelect);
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
                return View(modeloEncrequisicion);
            }

        }


        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositoriorequisicion.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, Encrequisicion modeloEncrequisicion)
        {
            if (id != modeloEncrequisicion.IDRequisicion)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloEncrequisicion);
            }

            await _repositoriorequisicion.ModificarAsync(modeloEncrequisicion);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositoriorequisicion.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }





        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriorequisicion.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar el sector para eliminación: {ex.Message}";
                return View("Error");
            }
        }


        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoriorequisicion.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoriorequisicion.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }







    }

}



