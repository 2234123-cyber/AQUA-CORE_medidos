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
    public class ConceptosController : Controller
    {

        private readonly IRepositorioConceptos _repositorioConceptos;
        private readonly IRepositorioRubros _repositorioRubros;
        private readonly IRepositorioTipoConcepto _repositorioTipoConcepto;
        private readonly IRepositorioClaveunidad _repositorioClaveunidad;
        private readonly IRepositorioClaveproducto _repositorioClaveproducto;


        public ConceptosController(IRepositorioConceptos repositorioconceptos, IRepositorioRubros repositorioRubros, 
            IRepositorioTipoConcepto repositorioTipoConcepto, IRepositorioClaveunidad repositorioClaveunidad, IRepositorioClaveproducto repositorioClaveproducto)
        {
            this._repositorioConceptos = repositorioconceptos;
            this._repositorioRubros = repositorioRubros;
            this._repositorioTipoConcepto = repositorioTipoConcepto;
            this._repositorioClaveunidad = repositorioClaveunidad;
            this._repositorioClaveproducto = repositorioClaveproducto;
            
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
                var listadoConceptos = await _repositorioConceptos.ObtenerListado();
                string date1 = DateTime.UtcNow.ToString("dd-MM-yyyy");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("CatalogoAlgoritmos");

                    // Establecer el título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Algoritmos";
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
                    worksheet.Cells[5, 1].Value = "Clave";
                    worksheet.Cells[5, 2].Value = "Descripción";
                    worksheet.Cells[5, 3].Value = "Acción";
                    worksheet.Cells[5, 4].Value = "Número de Meses";
                    worksheet.Cells[5, 5].Value = "Cambiar Estado";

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
                    foreach (var concepto in listadoConceptos)
                    {
                        worksheet.Cells[row, 1].Value = concepto.Id_Concepto;
                        worksheet.Cells[row, 2].Value = concepto.Descripcion;
                        worksheet.Cells[row, 4].Value = concepto.Monto_Inicial;
                        worksheet.Cells[row, 5].Value = concepto.Rubro;
                        worksheet.Cells[row, 5].Value = concepto.Sistema;
                        worksheet.Cells[row, 5].Value = concepto.Tipo_Concepto;
                        worksheet.Cells[row, 5].Value = concepto.AplicaIVA;
                        worksheet.Cells[row, 5].Value = concepto.cta_cont;
                        worksheet.Cells[row, 5].Value = concepto.vsm;
                        worksheet.Cells[row, 5].Value = concepto.obsoleto;
                        worksheet.Cells[row, 5].Value = concepto.unidadsat;
                        worksheet.Cells[row, 5].Value = concepto.clavesat;
                        worksheet.Cells[row, 5].Value = concepto.porcentaje;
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


    }

}



