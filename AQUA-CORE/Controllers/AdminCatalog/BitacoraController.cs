using AQUA_CORE.Administracion;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;
using AQUA_CORE.ViewsModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.AdminCatalog
{
    public class BitacoraController : Controller
    {
        private readonly IRepositorioBitacora _repositorioBitacora;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public BitacoraController(IRepositorioBitacora repositorioBitacora, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioBitacora = repositorioBitacora;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
        }


        [HttpGet("Bitacora/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var BITACORA= await _repositorioBitacora.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedBITACORA = BITACORA
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(BITACORA.Count() / (double)pageSize);

            return View(pagedBITACORA);
        }

        // GET: Almacenes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Almacenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(bitacora modelobitacora)
        {
            if (!ModelState.IsValid)
            {
                return View(modelobitacora);
            }

            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositorioBitacora.CrearAsync(modelobitacora);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {
                ViewBag.DIRECCION = await _repositorioBitacora.ObtenerListado();
                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modelobitacora);
            }
            return RedirectToAction("Index");
        }

        // GET: Almacenes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bita = await _repositorioBitacora.ObtenerDetalleAsync(id);
            if (bita == null)
            {
                return NotFound();
            }

            return View(bita);
        }

        // GET: Almacenes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                var bita = await _repositorioBitacora.ObtenerDetalleAsync(id);
                if (bita == null)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al intentar cargar la bitacora para eliminación: {ex.Message}";
                return View("Error");
            }
        }


        // Método para generar reporte PDF
        public async Task<IActionResult> GenerarReportePDFBitacora()
        {
            // Obtener el listado desde el repositorio de forma asíncrona

            IEnumerable<bitacora> enumerablebitacora = await _repositorioBitacora.ObtenerListado();
            List<bitacora> listado = enumerablebitacora.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listado.ToList());

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            return File(pdfBytes, "application/pdf", "Reportebitacora.pdf");
        }

        // Método para imprimir catálogo en Excel
        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var direccionesvista = await _repositorioBitacora.ObtenerListado();
                var stream = await _repositorioBitacora.GenerarCatalogoExcelAsync(direccionesvista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_bitacora.xlsx");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de bitacora en Excel: {ex.Message}";
                return View("Error");
            }



        }

        [HttpGet]
        public async Task<IActionResult> PedirFechas()
        {
            // Crear una instancia de Intervalodefecha con valores predefinidos
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),               // Fecha actual para Fechainicio
                Fechafinal = DateTime.Now   // Fecha actual + 7 días para Fechafinal
            };

            // Pasar el modelo a la vista
            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> PedirFechas(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<bitacora> Bitacora = (List<bitacora>)await _repositorioBitacora.ObtenerListadovfechas(intervalo.Fechainicio, intervalo.Fechafinal);

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString();
                // Generar el archivo PDF y retornarlo para su descarga
              

              
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }

           
            public async Task<IActionResult> XUsuario(int IDUsuario, int pageNumber = 1)
            {
                var BITACORA = await _repositorioBitacora.ObtenerListadoXusuario(IDUsuario);

                // Número de elementos por página
                int pageSize = 10;

               
                if (pageNumber <= 0)
                {
                    pageNumber = 1; // Si el número de página no es válido, lo establecemos en 1
                }

              
                var pagedBITACORA = BITACORA
                    .Skip((pageNumber - 1) * pageSize) 
                    .Take(pageSize) 
                    .ToList();

                
                ViewBag.CurrentPage = pageNumber;
                ViewBag.TotalPages = (int)Math.Ceiling(BITACORA.Count() / (double)pageSize);

                // Retornar la vista con los registros paginados
                return View(pagedBITACORA);
            }

            public IActionResult XUsuario()
            {
                return View();
            }
        }


    }

