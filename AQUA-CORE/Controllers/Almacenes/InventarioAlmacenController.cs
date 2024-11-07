using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Compras;
using AQUA_CORE.Servicios.Inventario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AQUA_CORE.Controllers.Almacenes
{
    public class InventarioAlmacenController : Controller
    {
        private readonly IRepositorioMovimientosKardex _repositorioMovimientosKardex;
        private readonly IRepositorioInventario _RepositorioInventario;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IRepositorioAlmacenes _repositorioAlmacenes;
        private readonly IPdfServicioInventario _pdfService;



        public InventarioAlmacenController(IRepositorioMovimientosKardex RepositorioMovimientosKardex, IRepositorioInventario RepositorioInventario,
            IRespositorioDatosEmpresa RespositorioDatosEmpresa, IRepositorioAlmacenes repositorioAlmacenes, IPdfServicioInventario pdfService)
        {

            this._repositorioMovimientosKardex = RepositorioMovimientosKardex;
            this._RepositorioInventario = RepositorioInventario;
            this._datosEmpresaService = RespositorioDatosEmpresa;
            _repositorioAlmacenes = repositorioAlmacenes;     
            _pdfService = pdfService;
        }

        [HttpGet("InventarioAlmacen/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _RepositorioInventario.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.Id).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> KardexMovimientos(int idConcepto, int idAlmacen, int page = 1, int pageSize = 10)
        {
            try
            {
                // Obtener listado de movimientos
                var listadoMovimientos = await _repositorioMovimientosKardex.ObtenerListado(idConcepto, idAlmacen);

                // Asignar las descripciones de Concepto y Almacen para mostrar en la vista
                if (listadoMovimientos.Any())
                {
                    ViewBag.Concepto = listadoMovimientos.First().DescripcionConcepto;
                    ViewBag.Almacen = listadoMovimientos.First().NombreAlmacen;
                }

                // Paginación: seleccionar elementos de la página actual
                var elementosPaginados = listadoMovimientos
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Calcular el número total de elementos y páginas
                int count = listadoMovimientos.Count(); // Total de elementos
                ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
                ViewBag.CurrentPage = page;

                return View(elementosPaginados);
            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine($"Error al obtener movimientos del Kardex: {ex.Message}");
                return View("Error");
            }
        }




        // GET: InventarioAlmacen/Details/5
        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(InventarioAlmacen modeloInventarioAlmacen)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloInventarioAlmacen);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _RepositorioInventario.Agregar(modeloInventarioAlmacen);

            return RedirectToAction("Index");
        }
        // GET: InventarioAlmacen/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: InventarioAlmacen/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InventarioAlmacen/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InventarioAlmacen/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        //public IActionResult SeleccionarExcel()
        //{
        //    return View();
        //}




        public async Task<IActionResult> SeleccionarExcel()
        {
            try
            {
                // Usamos el método ObtenerComboAsync para obtener la lista de almacenes
                var almacenes = await _repositorioAlmacenes.ObtenerComboAsync(0); // 0 es el id por defecto, o puedes pasarlo dinámicamente si lo necesitas

                // Verifica que la lista de almacenes no esté vacía
                if (almacenes == null || !almacenes.Any())
                {
                    ViewBag.ErrorMessage = "No se encontraron almacenes.";
                    return View("Error");
                }

                var modelo = new GenerarReporteExcel
                {
                    ItemsList = new SelectList(almacenes, "Value", "Text"), // Asignamos la lista de almacenes al modelo
                    selectedData = null // Inicializa con valor nulo, o puedes asignar un valor predeterminado
                };

                return View(modelo);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cargar los almacenes: {ex.Message}";
                return View("Error");
            }
        }


        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var requisicionVista = await _RepositorioInventario.ObtenerListadoV();
                var stream = await _RepositorioInventario.GenerarCatalogoExcelAsync(requisicionVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_Inventario.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Inventario en Excel: {ex.Message}";
                return View("Error");
            }
        }


        // Este método será el encargado de generar el Excel filtrado por el almacén seleccionado
        [HttpPost]
        public async Task<IActionResult> ImprimirCatalogoExcelPorAlmacen(int selectedData)
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var inventarioFiltrado = await _RepositorioInventario.ObtenerListadoFiltradoPorAlmacen(selectedData);
                var stream = await _RepositorioInventario.GenerarCatalogoExcelAsync(inventarioFiltrado, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_Inventario.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Inventario en Excel: {ex.Message}";
                return View("Error");
            }
        }




        public async Task<IActionResult> GenerarReportePDF()
        {
            // Obtener la lista de estados desde el repositorio
            IEnumerable<CAlmacenes> listaRegion = await _repositorioAlmacenes.ObtenerListado();


            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaRegion, "IDAlmacenes", "Nombre_almacen")
            };

            return View(viewModel);
        }

        public async Task<IActionResult> GenerarReportePDFInventario()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<vinventarioalmacen> enumerableRuta = await _RepositorioInventario.ObtenerListadoV();
            List<vinventarioalmacen> listadoRuta = enumerableRuta.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoRuta);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteInventarioAlmacen.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(string selectedData)
        {
            try
            {
                // Obtener el nombre completo del estado a partir de la clave
                string nombrealmacen = await _repositorioAlmacenes.ObtenerNombreAlmacenPorInventarioAsync(selectedData);

                // se utiliza el nombre completo del estado para obtener los municipios
                IEnumerable<vinventarioalmacen> municipiosPorRegion = await _RepositorioInventario.ObtenerInventarioPorAlmacenAsync(nombrealmacen);

                // Verificar si se encontraron municipios
                if (!municipiosPorRegion.Any())
                {
                    throw new Exception($"No se encontraron : {nombrealmacen}");
                }

                // Convertir a lista
                List<vinventarioalmacen> listadoRuta = municipiosPorRegion.ToList();

                // Generar el PDF con los municipios obtenidos
                byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoRuta);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return NotFound("No se pudo generar el reporte PDF.");
                }

                // Retornar el PDF
                return File(pdfBytes, "application/pdf", "ReporteAlmacen" + selectedData + ".pdf");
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
