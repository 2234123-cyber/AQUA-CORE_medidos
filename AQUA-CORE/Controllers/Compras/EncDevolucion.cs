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

namespace AQUA_CORE.Controllers.Compras
{
    public class EncDevolucion : Controller
    {

        private readonly IRepositorioEncdevolucion _repositorioEncdevolucion;
       
        public EncDevolucion(IRepositorioEncdevolucion RepositorioEncdevolucion)
        {

            this._repositorioEncdevolucion = RepositorioEncdevolucion;
            
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioEncdevolucion.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDDevolucion).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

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

       
        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioEncdevolucion.ObtenerDetalleAsync(id);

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
                var ordenCompra = await _repositorioEncdevolucion.ObtenerDetalleAsync(id);
                if (ordenCompra == null)
                {
                    return NotFound();
                }

                await _repositorioEncdevolucion.CancelarAsync(id);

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



