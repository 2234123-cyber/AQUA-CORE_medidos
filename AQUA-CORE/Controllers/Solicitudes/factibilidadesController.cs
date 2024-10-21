using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Layout.Borders;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios.Administracion;
using SIAAPI.Reportes;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models.Solicitud;

namespace YourNamespace.Controllers
{
    public class FactibilidadesController : Controller
    {
        private readonly IFactibilidadRepositorio _repositorioFactibilidad;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioTipoUsuario _repositoriotipousuario;
        private readonly IRepositorioBrigada _repositorioBrigada;
        private readonly IRepositorioSolicitudUsuario _repositorioSolicitudUsuario;
        private readonly IRepositorioDiametro _repositorioDiametro;
        private readonly IRepositoriofuenteAbastecimiento _repositoriofuenteAbaste;
       public FactibilidadesController(
            IFactibilidadRepositorio repositorioFactibilidad,
            IRespositorioDatosEmpresa datosEmpresaService,
            IPdfServicioCatalogo pdfService, 
            IRepositorioTipoUsuario repositoriotipousuario,
            IRepositorioBrigada repositorioBrigada,
            IRepositorioSolicitudUsuario repositorioSolicitudUsuario,
            IRepositorioDiametro repositorioDiametro,
            IRepositoriofuenteAbastecimiento repositoriofuenteAbaste)
        {
            _repositorioFactibilidad = repositorioFactibilidad;
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositoriotipousuario = repositoriotipousuario;
            _repositorioBrigada = repositorioBrigada;
            _repositorioSolicitudUsuario = repositorioSolicitudUsuario;
            _repositorioDiametro = repositorioDiametro;
            _repositoriofuenteAbaste = repositoriofuenteAbaste;
        }

        [HttpGet("Factibilidades/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var factibilidad = await _repositorioFactibilidad.ObtenerListadoAsyncv();

            int pageSize = 10;
            int pageNumber = page ?? 1;

            var pagedfactibilidad = factibilidad
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(factibilidad.Count() / (double)pageSize);

            return View(pagedfactibilidad);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int IDSolicitud)
        {
           
            Factibilidad factibilidad = new Factibilidad();
            factibilidad.ID_Solicitud= IDSolicitud;
            factibilidad.Fecha_Inspeccion = DateTime.Today;
            var brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.ID_Brigada = brigada;

            var tipoUsuarios = await _repositoriotipousuario.ObtenerListado();
            ViewBag.ID_Tipo_Verificado = tipoUsuarios;

           var diametro = await _repositorioDiametro.ObtenerListado();
            ViewBag.ID_Diametro_Toma = diametro;

            var fuente = await _repositoriofuenteAbaste.ObtenerListado();
            ViewBag.ID_FuenteAbastecimiento = fuente;



            return View(factibilidad);
        }
        [HttpPost]
        // GET: Solicitudes/Create
        public async Task<IActionResult> Create(Factibilidad factibilidad)
        {

            factibilidad.Estado = "Activo";
           

            await _repositorioFactibilidad.CrearAsync(factibilidad);

            return RedirectToAction("Index");

            return View(factibilidad);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var factibilidad = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

            if (factibilidad == null)
            {
                return NotFound();
            }

            // Obtener los listados de catálogos necesarios para la vista
            ViewBag.ID_Tipo_Verificado = await _repositoriotipousuario.ObtenerListado();
            ViewBag.ID_Brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.ID_Diametro_Toma = await _repositorioDiametro.ObtenerListado();
            ViewBag.ID_FuenteAbastecimiento = await _repositoriofuenteAbaste.ObtenerListado();

            return View(factibilidad);
        }

        // POST: Factibilidades/Edit/5
        [HttpPost]
        
        public async Task<IActionResult> Edit(int id, Factibilidad factibilidad)
        {
            

            // Obtener nuevamente los listados de catálogos por si el modelo no pasa las validaciones
            ViewBag.ID_Tipo_Verificado = await _repositoriotipousuario.ObtenerListado();
            ViewBag.ID_Brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.ID_Diametro_Toma = await _repositorioDiametro.ObtenerListado();
            ViewBag.ID_FuenteAbastecimiento = await _repositoriofuenteAbaste.ObtenerListado();

            factibilidad.Estado = "Activo";

            await _repositorioFactibilidad.ModificarAsync(factibilidad);
                    return RedirectToAction(nameof(Index));       
        }
        
        public async Task<IActionResult> Details(int id)
        {
            
            var factibilidades = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

            var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync((int)factibilidades.ID_Tipo_Verificado);
            var brigada = await _repositorioBrigada.ObtenerDetalleAsyncint((int)factibilidades.ID_Brigada);           
            var diametro = await _repositorioDiametro.ObtenerDetalleAsync((int)factibilidades.ID_Diametro_Toma);
            var fuente = await _repositoriofuenteAbaste.ObtenerDetalleAsynci((int)factibilidades.ID_FuenteAbastecimiento);

            // Asignar las descripciones obtenidas a ViewBag para usarlas en la vista
            ViewBag.TipoUsuario = tipousuario.Descripcion;
            ViewBag.Brigada = brigada.NOMBRE;
            ViewBag.Fuente = fuente.nombre;
            ViewBag.Diametro = diametro.Descripcion;

            return View(factibilidades);
        }


        // GET: Factibilidades/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var factibilidad = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

            if (factibilidad == null)
            {
                return NotFound();
            }

            return View(factibilidad);
        }

        // POST: Factibilidades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            var factibilidad = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

            if (factibilidad == null)
            {
                return NotFound();
            }

            await _repositorioFactibilidad.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Factibilidades/GenerarReportePDF
        public async Task<IActionResult> GenerarReportePDFFactibilidades()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<Factibilidad> enumerableAlgoritmos = await _repositorioFactibilidad.ObtenerListadoAsync();
            List<Factibilidad> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "Reporte_Factibilidades.pdf");
        }

        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var solicitudes = await _repositorioFactibilidad.ObtenerListadoAsync();
                var stream = await _repositorioFactibilidad.GenerarCatalogoExcelAsync(solicitudes, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_solicitudes.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Solicitudes en Excel: {ex.Message}";
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioFactibilidad.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Factibilidades/Activar/5
        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioFactibilidad.Activar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}




