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

namespace AQUA_CORE.Controllers
{
    public class DepartamentosController : Controller
    {

        private readonly IRepositorioDepartamentos _repositoridepartamentos;
        private readonly IRepositorioRoles _repositorioroles;



        public DepartamentosController(IRepositorioDepartamentos repoitorioDepartamentos, IRepositorioRoles repositorioRoles)
        {

            this._repositoridepartamentos = repoitorioDepartamentos;
            this._repositorioroles = repositorioRoles;
        }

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
                var listadoAlgoritmos = await _repositoridepartamentos.ObtenerListado();
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoDepartamentos");

                    // Establecer el título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Departamentos";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Establecer la fecha
                    worksheet.Cells["A2:E2"].Merge = true;
                    worksheet.Cells["A2"].Value = date1;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:E3"].Merge = true;
                    worksheet.Cells["A3"].Value = "COMISION DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE ACTOPAN, HIDALGO";
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "iD Departamento";
                    worksheet.Cells[5, 2].Value = "Nombre Departamento";
                    worksheet.Cells[5, 3].Value = "Responsable";
                    worksheet.Cells[5, 4].Value = "Clave Departamentos";
                    worksheet.Cells[5, 5].Value = "Activo";
                    worksheet.Cells[5, 6].Value = "Rol ID";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:E5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Rellenar la hoja de trabajo con los datos de los algoritmos
                    int row = 6;
                    foreach (var algoritmo in listadoAlgoritmos)
                    {
                        worksheet.Cells[row, 1].Value = algoritmo.idDepartamento;
                        worksheet.Cells[row, 2].Value = algoritmo.NombreDepartamento;
                        worksheet.Cells[row, 3].Value = algoritmo.Responsable;
                        worksheet.Cells[row, 4].Value = algoritmo.Clave_Departamento;
                        worksheet.Cells[row, 5].Value = algoritmo.Activo;
                        worksheet.Cells[row, 5].Value = algoritmo.Rol_ID;
                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells.AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    // Devolver el archivo Excel como resultado de la acción
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_algoritmos.xlsx");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al imprimir el catálogo de algoritmos en Excel: {ex.Message}";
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



    }

}



