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
using iText.Commons.Actions.Contexts;
using AQUA_CORE.Servicios.Compras;
using AQUA_CORE.Models.Compras;
using Microsoft.AspNetCore.Server.IIS.Core;

namespace AQUA_CORE.Controllers
{


    public class GetConceptosController : Controller
    {

        private readonly IRepositorioConceptos _repositorioConceptos;
        private readonly IRepositorioCompras _repositorioCompras;
        private readonly IRepositorioRubros _repositorioRubros;
        
    
      

        private readonly DbA8c8a1Aquan6Context _context;
      
        public GetConceptosController(IRepositorioConceptos repositorioconceptos, IRepositorioRubros repositorioRubros, /*IRepositorioCompras repositorioCompras,*/ DbA8c8a1Aquan6Context context)
        {
           
            this._repositorioConceptos = repositorioconceptos;
            this._repositorioRubros = repositorioRubros;
            //this._repositorioCompras = repositorioCompras;
           
           
            _context = context;

        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoConceptos = await _repositorioConceptos.ListadoConceptosC();



            var ElementosPag = listadoConceptos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoConceptos.OrderBy(e => e.Id_Concepto).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);
        }


        public async Task<IActionResult> CarritoC(int IDProveedor)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoCarrito = await _repositorioCompras.ObtenerListado();



            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoCarrito.OrderBy(e => e.IDCarrito).Count(); // Total number of elements


           

            return View(listadoCarrito);
        }



        public async Task<IActionResult> AddCarrito(CarritoC carrito, decimal Cantidad, int IDConcepto)
        {

            //OBTENER EL ID DE USUARIO QUE INGRESA
            carrito.Usuario = 0;
         
            carrito.Precio = 0;
            carrito.Nota = "";
            carrito.IDMoneda = 0;
            carrito.Cantidad = Cantidad;
            carrito.IDConcepto = IDConcepto;
            carrito.IDProveedor = 0;
            try
            {
                _context.Add(carrito);
                await _context.SaveChangesAsync();
                return RedirectToAction("CarritoC");
            }
            catch (Exception e)
            {

            }
           

            return RedirectToAction("Index");
        }


    }

}



