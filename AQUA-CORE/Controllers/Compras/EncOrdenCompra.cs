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

namespace AQUA_CORE.Controllers
{
    public class EncOrdenCompraController : Controller
    {

        private readonly IRepositorioencordencompra _repositorioencordencompra;
        private readonly IRepositorioCarritoC _repositorioCarritoC;
        private readonly IRepositoriodetordencompra _repositoriodetordencompra;

        public EncOrdenCompraController(IRepositorioencordencompra Repositorioencordencompra, IRepositoriodetordencompra Repositoriodetordencompra, IRepositorioCarritoC RepositorioCarritoC)
        {

            this._repositorioencordencompra = Repositorioencordencompra;
            this._repositorioCarritoC = RepositorioCarritoC;
            this._repositoriodetordencompra = Repositoriodetordencompra;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioencordencompra.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDOrdenCompra).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {
            // Obtener los conceptos desde el repositorio de carrito
            var conceptosCarrito = await _repositorioCarritoC.ObtenerListadoV();

            // Asignar los conceptos al ViewBag
            ViewBag.Carrito = conceptosCarrito;

            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Crear(encordencompra modeloEncordencompra, List<int> conceptosSeleccionados)
        {
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, recargar la lista de conceptos
                ViewBag.Carrito = await _repositorioCarritoC.ObtenerListadoV();
                return View(modeloEncordencompra);
            }

            try
            {
                // Insertar el encabezado en la tabla 'Encrequisicion'
                int IDOrdenCompra = await _repositorioencordencompra.CrearAsync(modeloEncordencompra);

                // Insertar los detalles en la tabla 'DetRequisicion'
                foreach (var conceptoId in conceptosSeleccionados)
                {
                    var detalle = new detordencompra
                    {
                        IDOrdenCompra = IDOrdenCompra,  // Usamos el ID recién insertado
                        IDConcepto = conceptoId,
                        Cantidad = 0,
                        Costo = 0,
                        CantidadPedida = 0,
                        Descuento = 0,
                        Importe = 0,
                        IVA = 0,
                        ImporteIva = 0,
                        ImporteTotal = 0,
                        Nota = "",                   
                        Suministro = 0,
                        Status = "",
                        IDDetExterna = 0
                    };

                    await _repositoriodetordencompra.CrearAsync(detalle);
                }

                // Redirigir al Index después de la inserción
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Recargar los conceptos en caso de excepción
                ViewBag.Carrito = await _repositorioCarritoC.ObtenerListadoV();
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar la requisición: {ex.Message}");
                return View(modeloEncordencompra);
            }
        }



        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioencordencompra.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, encordencompra modeloencordencompra)
        {
            if (id != modeloencordencompra.IDOrdenCompra)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloencordencompra);
            }

            await _repositorioencordencompra.ModificarAsync(modeloencordencompra);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioencordencompra.ObtenerDetalleAsync(id);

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
                var sector = await _repositorioencordencompra.ObtenerDetalleAsync(id);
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
                var sector = await _repositorioencordencompra.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioencordencompra.EliminarAsync(id);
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



