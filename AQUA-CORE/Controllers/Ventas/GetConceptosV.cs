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
using AQUA_CORE.Servicios.Ventas;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Models.Ventas;
using AQUA_CORE.Models.Clientes;
using Microsoft.AspNetCore.Server.IIS.Core;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Controllers
{


    public class GetConceptosVController : Controller
    {

        private readonly IRepositorioConceptos _repositorioConceptos;
        private readonly IRepositorioCarritoV _repositorioCarritoV;
        private readonly IRepositorioProveedores _repositorioProveedores;
        private readonly IRepositorioCliente _repositorioCliente;
        private readonly IRepositorioResumenT _repositorioTotales;
        private readonly IRepositorioUsuario _repositorioUsuario;
        private readonly UserManager<UsuarioCore> _userManager;


        public GetConceptosVController(IRepositorioConceptos repositorioconceptos, IRepositorioCarritoV RepositorioCarritoV,
            SignInManager<UsuarioCore> signInManager, UserManager<UsuarioCore> userManager, IRepositorioProveedores RepositorioProveedores, 
            IRepositorioResumenT resumenT, IRepositorioCliente RepositorioCliente, IRepositorioUsuario RepositorioUsuario)
        {
            _userManager = userManager;
           
            this._repositorioConceptos = repositorioconceptos;
            _repositorioTotales = resumenT;
         
            //this._repositorioCompras = repositorioCompras;
            this._repositorioCarritoV = RepositorioCarritoV;
            this._repositorioProveedores = RepositorioProveedores;
            this._repositorioCliente = RepositorioCliente;
            this._repositorioUsuario = RepositorioUsuario;

        }

        [HttpGet("GetConceptosV/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Obtener el objeto completo del usuario autenticado
            var usuario = await _userManager.FindByIdAsync(userId);

            //ViewBag.UsuarioR = usuario.Id;

            // Obtener el listado completo de conceptos
            var listadoConceptos = await _repositorioConceptos.ObtenerListadoCarritoV();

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


        public async Task<IActionResult> CarritoV(int idproveedor)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Obtener el objeto completo del usuario autenticado
            var usuario = await _userManager.FindByIdAsync(userId);

            //ViewBag.UsuarioR = usuario.Id;
            var listadoCarrito = await _repositorioCarritoV.ObtenerListadoV(userId);
            ViewBag.Carrito = listadoCarrito;
            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoCarrito.OrderBy(e => e.idcarrito).Count(); // Total number of elements
            IEnumerable<Usuario> listado = await _repositorioUsuario.ObtenerListado();
            ViewBag.Usuarios = listado;
            var totales = await _repositorioTotales.ObtenerTotalesCarritoV(userId);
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



        public async Task<IActionResult> AddCarrito(CarritoV carrito, decimal Cantidad, int IDConcepto, string Usuario)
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
                await _repositorioCarritoV.CrearAsync(carrito);

                return RedirectToAction("CarritoV");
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

            var ruta = await _repositorioCarritoV.ObtenerDetalleAsync(id);
            IEnumerable<CConceptos> listado = await _repositorioConceptos.ObtenerListado();
            ViewBag.Rubros = listado;
          

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CarritoV modeloCarrito)
        {
            if (id != modeloCarrito.IDCarrito)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloCarrito);
            }

            await _repositorioCarritoV.ModificarAsync(modeloCarrito);

            return RedirectToAction("Index");
        }



        [HttpPost]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0) // id == 0 ya que id es de tipo int
            {
                return Json(new { success = false, message = "El ID no es válido." });
            }

            try
            {
                var sector = await _repositorioCarritoV.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return Json(new { success = false, message = "El sector no existe." });
                }

                await _repositorioCarritoV.EliminarAsync(id);
                return Json(new { success = true, message = "El sector ha sido eliminado exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error al eliminar el sector: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> Edititem (int id, decimal cantidad, string nota, decimal precio)
        {
            if (nota==null)
            {
                nota = "";
            }
            var carrito = await _repositorioCarritoV.ObtenerDetalleAsync(id);
            carrito.Precio = precio;
            carrito.Cantidad = cantidad;
            carrito.Nota=nota;
           


            try
            {
                // Registro de los valores recibidos
                

                

                await _repositorioCarritoV.ModificarAsync(carrito);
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



public class ResumenTV
{

    public decimal Subtotal { get; set; }

    public decimal IVA { get; set; }

    public decimal Total { get; set; }


}
