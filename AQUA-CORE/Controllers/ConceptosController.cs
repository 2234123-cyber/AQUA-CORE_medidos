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
    public class ConceptosController : Controller
    {

        private readonly IRepositorioConceptos _repositorioConceptos;
        private readonly IRepositorioRubros _repositorioRubros;
        private readonly IRepositorioTipoConcepto _repositorioTipoConcepto;
        private readonly IRepositorioClaveunidad _repositorioClaveunidad;
        private readonly IRepositorioClaveproducto _repositorioClaveproducto;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;


        public ConceptosController(IRepositorioConceptos repositorioconceptos, IRepositorioRubros repositorioRubros, 
            IRepositorioTipoConcepto repositorioTipoConcepto, IRepositorioClaveunidad repositorioClaveunidad,
            IRepositorioClaveproducto repositorioClaveproducto, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {
            this._repositorioConceptos = repositorioconceptos;
            this._repositorioRubros = repositorioRubros;
            this._repositorioTipoConcepto = repositorioTipoConcepto;
            this._repositorioClaveunidad = repositorioClaveunidad;
            this._repositorioClaveproducto = repositorioClaveproducto;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoConceptos = await _repositorioConceptos.ObtenerListadoV();
            


            var ElementosPag = listadoConceptos.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoConceptos.OrderBy(e => e.Id_Concepto).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);
        }

        public async Task<IActionResult> Crear()
        {
       
            IEnumerable<CRubros> listado = await _repositorioRubros.ObtenerListado();
            ViewBag.Rubros = listado;
            IEnumerable<CTipoConcepto> listadoTC = await _repositorioTipoConcepto.ObtenerListado();
            ViewBag.TipoConcepto = listadoTC;
            IEnumerable<CClaveunidad> listadoCU = await _repositorioClaveunidad.ObtenerListado();
            ViewBag.Claveunidad = listadoCU;
            IEnumerable<CClaveproductoservicio> listadoPS = await _repositorioClaveproducto.ObtenerListado();
            ViewBag.Claveproducto = listadoPS;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CConceptos modeloConceptos)
        {
            // Obtener los datos necesarios para la vista en caso de error
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioConceptos.CrearAsync(modeloConceptos);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

                ViewBag.Rubros = await _repositorioRubros.ObtenerListado();
                ViewBag.TipoConcepto = await _repositorioTipoConcepto.ObtenerListado();
                ViewBag.Claveunidad = await _repositorioClaveunidad.ObtenerListado();
                ViewBag.Claveproducto = await _repositorioClaveproducto.ObtenerListado();

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloConceptos);
            }

            return RedirectToAction("Index");
        }




        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositorioConceptos.ObtenerDetalleAsync(id);
            IEnumerable<CRubros> listado = await _repositorioRubros.ObtenerListado();
            IEnumerable<CTipoConcepto> listado1 = await _repositorioTipoConcepto.ObtenerListado();
            IEnumerable<CClaveunidad> listado2 = await _repositorioClaveunidad.ObtenerListado();
            IEnumerable<CClaveproductoservicio> listado3 = await _repositorioClaveproducto.ObtenerListado();
            ViewBag.Rubros = listado;
            ViewBag.TipoConcepto = listado1;
            ViewBag.Claveunidad = listado2;
            ViewBag.Claveproducto = listado3;

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CConceptos modeloComunidades)
        {
            if (id != modeloComunidades.Id_Concepto)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloComunidades);
            }

            await _repositorioConceptos.ModificarAsync(modeloComunidades);

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await _repositorioConceptos.ObtenerDetalleAsync(id);

            var rubro = await _repositorioRubros.ObtenerDetalleAsync(rutaDetalle.Rubro);
            ViewBag.Rubros = rubro.Descripcion;
            var TC = await _repositorioTipoConcepto.ObtenerDetalleAsync(rutaDetalle.Tipo_Concepto);
            ViewBag.TipoConcepto = TC.descripicion;

            var CU = await _repositorioClaveunidad.ObtenerDetalleAsync(rutaDetalle.unidadsat);
            ViewBag.Claveunidad = CU.Nombre;
            var CP = await _repositorioClaveproducto.ObtenerDetalleAsync(rutaDetalle.clavesat);
            ViewBag.Claveproducto = CP.Descripcion;

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }




        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var conceptoVista = await _repositorioConceptos.ObtenerListadoV();
                var stream = await _repositorioConceptos.GenerarCatalogoExcelAsync(conceptoVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_conceptos.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de conceptos en Excel: {ex.Message}";
                return View("Error");
            }
        }




        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositorioConceptos.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                var rubro = await _repositorioRubros.ObtenerDetalleAsync(sector.Rubro);
                ViewBag.Rubros = rubro.Descripcion;

                var TC = await _repositorioTipoConcepto.ObtenerDetalleAsync(sector.Tipo_Concepto);
                ViewBag.TipoConcepto = TC.descripicion;


                var CU = await _repositorioClaveunidad.ObtenerDetalleAsync(sector.unidadsat);
                ViewBag.Claveunidad = CU.Nombre;

                var CP = await _repositorioClaveproducto.ObtenerDetalleAsync(sector.clavesat);
                ViewBag.Claveproducto = CP.Descripcion;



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
                var sector = await _repositorioConceptos.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositorioConceptos.EliminarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> GenerarReportePDF()
        {
            // Obtener la lista de estados desde el repositorio
            IEnumerable<CRubros> listaRubro = await _repositorioRubros.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaRubro, "id_Rubros", "Descripcion")
            };

            return View(viewModel);
        }



        public async Task<IActionResult> GenerarReportePDFConceptos()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<vista_conceptos> enumerableConceptos = await _repositorioConceptos.ObtenerListadoV();
            List<vista_conceptos> listadoConceptos = enumerableConceptos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoConceptos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteConceptos.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(string selectedData)
        {
            try
            {
                // Obtener el nombre completo del estado a partir de la clave
                string nombreConcepto = await _repositorioRubros.ObtenerConceptoPorRubroAsync(selectedData);

                // se utiliza el nombre completo del estado para obtener los municipios
                IEnumerable<vista_conceptos> municipiosPorConcepto = await _repositorioConceptos.ObtenerConceptoPorRubroAsync(nombreConcepto);

                // Verificar si se encontraron municipios
                if (!municipiosPorConcepto.Any())
                {
                    throw new Exception($"No se encontraron Conceptos para el Rubro: {nombreConcepto}");
                }

                // Convertir a lista
                List<vista_conceptos> listadoconcepto = municipiosPorConcepto.ToList();

                // Generar el PDF con los municipios obtenidos
                byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoconcepto);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return NotFound("No se pudo generar el reporte PDF.");
                }

                // Retornar el PDF
                return File(pdfBytes, "application/pdf", "ReporteConcepto_" + selectedData + ".pdf");
            }
            catch (Exception ex)
            {
                // manejar la excepción, se puede registrar o retornar un mensaje
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
                return StatusCode(500, $"Ocurrió un error al procesar la solicitud: {ex.Message}");
            }
        }

    }

}



