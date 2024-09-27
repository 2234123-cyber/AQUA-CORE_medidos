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
        private readonly IRepositorioResumenT _repositorioTotales;
        private readonly UserManager<UsuarioCore> _userManager;


        public GetConceptosController(IRepositorioConceptos repositorioconceptos, IRepositorioCarritoC RepositorioCarritoC, SignInManager<UsuarioCore> signInManager, UserManager<UsuarioCore> userManager, IRepositorioProveedores RepositorioProveedores, IRepositorioResumenT resumenT)
        {
            _userManager = userManager;
           
            this._repositorioConceptos = repositorioconceptos;
            _repositorioTotales = resumenT;
         
            //this._repositorioCompras = repositorioCompras;
            this._repositorioCarritoC = RepositorioCarritoC;
            this._repositorioProveedores = RepositorioProveedores;

        }


        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Obtener el objeto completo del usuario autenticado
            var usuario = await _userManager.FindByIdAsync(userId);

            //ViewBag.UsuarioR = usuario.Id;

            // Obtener el listado completo de conceptos
            var listadoConceptos = await _repositorioConceptos.ObtenerListadoCarritoC();

            // Si existe un valor de búsqueda, filtrar la lista por dicho valor
            if (!string.IsNullOrEmpty(searchString))
            {
                listadoConceptos = listadoConceptos
                    .Where(c => c.Descripcion_concepto.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Paginación
            var ElementosPag = listadoConceptos.Skip((page - 1) * pageSize).Take(pageSize);

            // Total de elementos después del filtrado
            int count = listadoConceptos.Count();

            // Calcular el número total de páginas
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.CurrentFilter = searchString;

            return View(ElementosPag);
        }


        public async Task<IActionResult> CarritoC(int idproveedor)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Obtener el objeto completo del usuario autenticado
            var usuario = await _userManager.FindByIdAsync(userId);

            //ViewBag.UsuarioR = usuario.Id;
            var listadoCarrito = await _repositorioCarritoC.ObtenerListadoV(userId);
            ViewBag.Carrito = listadoCarrito;
            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoCarrito.OrderBy(e => e.idcarrito).Count(); // Total number of elements
            IEnumerable<Proveedor> listado = await _repositorioProveedores.ObtenerListado();
            ViewBag.Proveedores = listado;
            var totales = await _repositorioTotales.ObtenerTotalesCarrito(userId);
            ViewBag.sumatoria= totales;
            return View(listadoCarrito);
        }



        //public async Task<IActionResult> AddCarrito(CarritoC carrito, decimal Cantidad, int IDConcepto, string Usuario)
        //{
        //    // Obtener el ID del usuario autenticado (ClaimTypes.NameIdentifier)
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    // Obtener el objeto completo del usuario autenticado
        //    var usuario = await _userManager.FindByIdAsync(userId);

        //    if (usuario != null)
        //    {
        //        // Asignar el nombre de usuario o cualquier otro campo que necesites al carrito
        //        carrito.Usuario = usuario.UserName; // O usa cualquier otra propiedad del usuario que quieras guardar
        //    }
        //    //OBTENER EL ID DE USUARIO QUE INGRESA
        //    carrito.Usuario = "";

        //    carrito.Precio = 0;
        //    carrito.Nota = "";
        //    carrito.IDMoneda = 0;
        //    carrito.Cantidad = Cantidad;
        //    carrito.IDConcepto = IDConcepto;
        //    carrito.IDProveedor = 0;
        //    try
        //    {
        //        _repositorioCarritoC.CrearAsync(carrito);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error al insertar datos: {ex.Message}");
        //        ModelState.AddModelError(string.Empty, "Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente.");
        //        return View(carrito);

        //    }


        //    return RedirectToAction("CarritoC");
        //}



        public async Task<IActionResult> AddCarrito(CarritoC carrito, decimal Cantidad, int IDConcepto, string Usuario)
        {
            // Obtener el ID del usuario autenticado
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Obtener el objeto completo del usuario autenticado
            var user = await _userManager.FindByIdAsync(userId);


            if (user != null)
            {
                // Añadir claim de NameIdentifier si no existe
                var claims = await _userManager.GetClaimsAsync(user);
                var nameIdentifierClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

                if (nameIdentifierClaim == null)
                {
                    var claim = new Claim(ClaimTypes.NameIdentifier, user.Id.ToString());
                    await _userManager.AddClaimAsync(user, claim);
                }

                // Asignar el usuario al carrito
                carrito.Usuario = user.Id;  // Asignamos el nombre de usuario
                carrito.Cantidad = Cantidad;
                carrito.IDConcepto = IDConcepto;
                carrito.Nota = "";
                await _repositorioCarritoC.CrearAsync(carrito);

                return RedirectToAction("CarritoC");
            }
            else
            {
                ModelState.AddModelError("", "Error obteniendo el usuario.");
                return View(carrito);
            }
        }


        public async Task<IActionResult> Editar(int id)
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
        public async Task<IActionResult> Editar(int id, CarritoC modeloCarrito)
        {
            if (id != modeloCarrito.IDCarrito)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloCarrito);
            }

            await _repositorioCarritoC.ModificarAsync(modeloCarrito);

            return RedirectToAction("Index");
        }



        public async Task<IActionResult> Eliminar(int id)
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
        public async Task<IActionResult> ConfirmarEliminacion(int id)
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

        [HttpPost]
        public async Task<IActionResult> Edititem (int id, decimal cantidad, string nota, decimal precio)
        {
            if (nota==null)
            {
                nota = "";
            }
            var carrito = await _repositorioCarritoC.ObtenerDetalleAsync(id);
            carrito.Precio = precio;
            carrito.Cantidad = cantidad;
            carrito.Nota=nota;
           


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

    }

}



public class ResumenT
{
   
    public decimal Subtotal { get; set; }

    public decimal IVA { get; set; }

    public decimal Total { get; set; }

   
}
