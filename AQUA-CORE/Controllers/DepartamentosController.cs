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
    public class DepartamentosController : Controller
    {

        private readonly IRepositorioDepartamentos _repositoridepartamentos;
        private readonly IRepositorioRoles _repositorioroles;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;

        public DepartamentosController(IRepositorioDepartamentos repoitorioDepartamentos, IRepositorioRoles repositorioRoles, IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService)
        {

            this._repositoridepartamentos = repoitorioDepartamentos;
            this._repositorioroles = repositorioRoles;
            this._datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
        }

        [HttpGet("Departamentos/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositoridepartamentos.ObtenerListadoV();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.idDepartamento).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {
            IEnumerable<CRoles> listado = await _repositorioroles.ObtenerListado();
            ViewBag.Nombre_Rol = listado;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(CDepartamentos modeloDepartamentos)
        {
            try
            {
                // Hacemos uso de la instancia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
                await _repositoridepartamentos.CrearAsync(modeloDepartamentos);
                Console.WriteLine("Datos insertados correctamente");
            }
            catch (Exception ex)
            {

                ViewBag.Nombre_Rol = await _repositorioroles.ObtenerListado();

                Console.WriteLine($"Error al insertar datos: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Ocurrió un error al insertar los datos. Por favor, inténtelo nuevamente. Error: {ex.Message}");
                return View(modeloDepartamentos);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {

            if (id == null)
            {
                return NotFound();
            }

            var ruta = await _repositoridepartamentos.ObtenerDetalleAsync(id);
            IEnumerable<CRoles> listado = await _repositorioroles.ObtenerListado();
            ViewBag.Nombre_Rol = listado;

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, CDepartamentos modeloDepartamentos)
        {
            if (id != modeloDepartamentos.idDepartamento)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloDepartamentos);
            }

            await _repositoridepartamentos.ModificarAsync(modeloDepartamentos);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departamentoDetalle = await _repositoridepartamentos.ObtenerDetalleAsync(id);
            var roles = await _repositorioroles.ObtenerDetalleAsync(departamentoDetalle.Rol_ID);
            ViewBag.Nombre_Rol = roles.nombre;

            if (departamentoDetalle == null)
            {
                return NotFound();
            }

            return View(departamentoDetalle);
        }




        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var departamentoVista = await _repositoridepartamentos.ObtenerListadoV();
                var stream = await _repositoridepartamentos.GenerarCatalogoExcelAsync(departamentoVista, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_departamento.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catálogo de Departamento en Excel: {ex.Message}";
                return View("Error");
            }
        }



        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var sector = await _repositoridepartamentos.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                var Rol = await _repositorioroles.ObtenerDetalleAsync(sector.Rol_ID);
                ViewBag.Nombre_Rol = Rol.nombre;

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
                var sector = await _repositoridepartamentos.ObtenerDetalleAsync(id);
                if (sector == null)
                {
                    return NotFound();
                }

                await _repositoridepartamentos.EliminarAsync(id);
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
            IEnumerable<CRoles> listaRol = await _repositorioroles.ObtenerListado();

            // Crear el modelo que será pasado a la vista
            var viewModel = new GenerarReportePDF
            {
                ItemsList = new SelectList(listaRol, "nombre", "descripcion")
            };

            return View(viewModel);
        }




        public async Task<IActionResult> GenerarReportePDFDepartamento()
        {
            // Obtener el listado desde el repositorio de forma asíncrona
            IEnumerable<vista_departamentos> enumerableDepartamento = await _repositoridepartamentos.ObtenerListadoV();
            List<vista_departamentos> listadoDepartamento = enumerableDepartamento.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoDepartamento);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteDepartamento.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> GenerarReportePDFEspecifico(string selectedData)
        {
            try
            {
                //// Obtener el nombre completo del estado a partir de la clave
                //string nombreEstado = await _repositorioestados.ObtenerNombreDepartamentoPorRolAsync(selectedData);

                // se utiliza el nombre completo del estado para obtener los municipios
                IEnumerable<vista_departamentos> municipiosPorRol = await _repositoridepartamentos.ObtenerDepartamentoPorRolAsync(selectedData);

                // Verificar si se encontraron municipios
                if (!municipiosPorRol.Any())
                {
                    throw new Exception($"No se encontraron municipios para el estado: {selectedData}");
                }

                // Convertir a lista
                List<vista_departamentos> listadoDepartamento = municipiosPorRol.ToList();

                // Generar el PDF con los municipios obtenidos
                byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoDepartamento);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return NotFound("No se pudo generar el reporte PDF.");
                }

                // Retornar el PDF
                return File(pdfBytes, "application/pdf", "ReporteDepartamento_" + selectedData + ".pdf");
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



