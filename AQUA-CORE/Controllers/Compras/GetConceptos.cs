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
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using AQUA_CORE.Models.Administracion;

namespace AQUA_CORE.Controllers
{
  

    public class GetConceptosController : Controller
    {

        private readonly IRepositorioConceptos _repositorioConceptos;
        private readonly IRepositorioCarritoC _repositorioCarritoC;
        private readonly IRepositorioProveedores _repositorioProveedores;
        private readonly UserManager<UsuarioCore> _userManager;


        public GetConceptosController(IRepositorioConceptos repositorioconceptos, IRepositorioCarritoC RepositorioCarritoC, UserManager<UsuarioCore> userManager, IRepositorioProveedores RepositorioProveedores)
        {
            _userManager = userManager;
            this._repositorioConceptos = repositorioconceptos;
         
            //this._repositorioCompras = repositorioCompras;
            this._repositorioCarritoC = RepositorioCarritoC;
            this._repositorioProveedores = RepositorioProveedores;

        }


        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var user = await _userManager.GetUserAsync(User);
            var userName = User.Identity.Name;
           
            var listadoConceptos = await _repositorioConceptos.ListadoConceptosC();

            var ElementosPag = listadoConceptos.Skip((page - 1) * pageSize).Take(pageSize);

              //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoConceptos.OrderBy(e => e.Id_Concepto).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);
        }


        public async Task<IActionResult> CarritoC(int idproveedor)
        {
           
            var listadoCarrito = await _repositorioCarritoC.ObtenerListadoV();
            ViewBag.Carrito = listadoCarrito;
            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoCarrito.OrderBy(e => e.idcarrito).Count(); // Total number of elements
            IEnumerable<Proveedor> listado = await _repositorioProveedores.ObtenerListado();
            ViewBag.Proveedores = listado;

            return View(listadoCarrito);
        }

     

        public async Task<IActionResult> AddCarrito(CarritoC carrito, decimal Cantidad, int IDConcepto, string Usuario)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Obtener el objeto completo del usuario autenticado
            var usuario = await _userManager.FindByIdAsync(userId);
            //OBTENER EL ID DE USUARIO QUE INGRESA
            carrito.Usuario = "";
         
            carrito.Precio = 0;
            carrito.Nota = "";
            carrito.IDMoneda = 0;
            carrito.Cantidad = Cantidad;
            carrito.IDConcepto = IDConcepto;
            carrito.IDProveedor = 0;
            try
            {
                _repositorioCarritoC.CrearAsync(carrito);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente.");
                return View(carrito);

            }


            return RedirectToAction("CarritoC");
        }


        


        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioCarritoC.ObtenerDetalleAsync(id);
            IEnumerable<CConceptos> listado = await _repositorioConceptos.ObtenerListado();
            ViewBag.Rubros = listado;
          

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CarritoC modeloCarritoC)
        {
            if (id != modeloCarritoC.IDCarrito)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloCarritoC);
            }

            await _repositorioCarritoC.ModificarAsync(modeloCarritoC);

            return RedirectToAction("CarritoC");
        }




        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositorioCarritoC.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                var concepto = await _repositorioConceptos.ObtenerDetalleAsync(sector.IDConcepto);
                ViewBag.Concepto = concepto.Descripcion;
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
                var sector = await _repositorioCarritoC.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioCarritoC.EliminarAsync(id);
                return RedirectToAction(nameof(CarritoC));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }
    }

}



