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
using Microsoft.AspNetCore.Mvc.ModelBinding;
using AQUA_CORE.Servicios.Compras;
using System.Security.Claims;

namespace AQUA_CORE.Controllers.Compras
{
    public class EncRecepcion : Controller
    {

        private readonly IRepositorioEncrecepcion _repositorioEncrecepcion;
        private readonly IRepositorioencordencompra _repositorioencordencompra;
        private readonly IRepositorioProveedores _repositorioProveedores;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;
        private readonly IRepositoriodetordencompra _repositoriodetordencompra;

        public EncRecepcion(IRepositorioEncrecepcion RepositorioEncrecepcion, IRepositorioencordencompra repositorioencordencompra)
        {

            this._repositorioEncrecepcion = RepositorioEncrecepcion;
            _repositorioencordencompra = repositorioencordencompra;

        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioEncrecepcion.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDRecepcion).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear(int IDOrdenCompra)
        {

            var oc = await _repositorioencordencompra.ObtenerDetalle(IDOrdenCompra);
            encrecepcion re = new encrecepcion();
            re.Fecha = DateTime.Now;
            re.IDProveedor= oc.IDProveedor;
            re.IDMetodoPago= oc.IDMetodoPago;
            re.IDFormaPago= oc.IDFormaPago;
            re.IDCondicionesPago= oc.IDCondicionesPago;
            re.IDUsoCFDI = oc.IDUsoCFDI;

            var proveedores = await _repositorioProveedores.ObtenerListado();
            ViewBag.IDProveedores = proveedores;


            var listaestausoCFDI = await _repositorioUsoCFDI.ObtenerListado();
            ViewBag.IDUsoCFDI = listaestausoCFDI;

            var listaMetodoPago = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.IDMetodoPago = listaMetodoPago;

            var listaformapago = await _repositorioFormaPago.ObtenerListado();
            ViewBag.IDFormaPago = listaformapago;

            var listacondicionespago = await _repositorioCondicionesPago.ObtenerListado();
            ViewBag.IDCondicionesPago = listacondicionespago;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var detalleOC = await _repositoriodetordencompra.ObtenerListado(oc.IDOrdenCompra);

            //foreach (detordencompra d in detalleOC)
            //{
            //    var rutaDetalleC = await _repositorioCarritoR.ObtenerDetalleCarritoR(userId, d.IDDetRequisicion);

            //    if (rutaDetalleC == null)
            //    {
            //        CarritoRequi carrito = new CarritoRequi
            //        {

            //        }
            //    }
            //}

            return View(re);
        }


        [HttpPost]
        public async Task<IActionResult> Crear(encrecepcion modeloencrecepcion)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloencrecepcion);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _repositorioEncrecepcion.CrearAsync(modeloencrecepcion);

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Detalles(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioEncrecepcion.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }





        public async Task<IActionResult> Cancelar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var ordenCompra = await _repositorioEncrecepcion.ObtenerDetalleAsync(id);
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
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var ordenCompra = await _repositorioEncrecepcion.ObtenerDetalleAsync(id);
                if (ordenCompra == null)
                {
                    return NotFound();
                }

                await _repositorioEncrecepcion.CancelarAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cancelar la orden de compra: {ex.Message}";
                return View("Error");
            }
        }



    }

}



