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
using AQUA_CORE.ViewsModels;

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
            factibilidad.ID_Solicitud = IDSolicitud;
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

            var Factibilidad = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

            var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync((int)Factibilidad.ID_Tipo_Verificado);
            var brigada = await _repositorioBrigada.ObtenerDetalleAsyncint((int)Factibilidad.ID_Brigada);
            var diametro = await _repositorioDiametro.ObtenerDetalleAsync((int)Factibilidad.ID_Diametro_Toma);
            var fuente = await _repositoriofuenteAbaste.ObtenerDetalleAsynci((int)Factibilidad.ID_FuenteAbastecimiento);

            // Asignar las descripciones obtenidas a ViewBag para usarlas en la vista
            ViewBag.TipoUsuario = tipousuario.Descripcion;
            ViewBag.Brigada = brigada.NOMBRE;
            ViewBag.Fuente = fuente.nombre;
            ViewBag.Diametro = diametro.Descripcion;

            return View(Factibilidad);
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
                List<vfactibilidades> Factibilidad = (List<vfactibilidades>)await _repositorioFactibilidad.ObtenerListadovfechas(intervalo.Fechainicio, intervalo.Fechafinal);

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString();
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(Factibilidad, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoFactibilidades.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }

        [HttpGet]
        public async Task<IActionResult> PedirFechasAutorizado()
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
        public async Task<IActionResult> PedirFechasAutorizado(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<vfactibilidades> Factibilidad = (List<vfactibilidades>)await _repositorioFactibilidad.ObtenerListadovfechasyestado(intervalo.Fechainicio, intervalo.Fechafinal, "Autorizado");

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString() + " ESTADO:AUTORIZADO";
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(Factibilidad, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoFactibilidad.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }

        [HttpGet]
        public async Task<IActionResult> PedirFechasContratado()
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
        public async Task<IActionResult> PedirFechasContratado(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<vfactibilidades> Factibilidad = (List<vfactibilidades>)await _repositorioFactibilidad.ObtenerListadovfechasyestado(intervalo.Fechainicio, intervalo.Fechafinal, "Autorizado");

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString() + " ESTADO:AUTORIZADO";
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(Factibilidad, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoFactibilidad.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }

        [HttpGet]
        public async Task<IActionResult> PedirFechasRechazado()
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
        public async Task<IActionResult> PedirFechasRechazado(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<vfactibilidades> Factibilidad = (List<vfactibilidades>)await _repositorioFactibilidad.ObtenerListadovfechasyestado(intervalo.Fechainicio, intervalo.Fechafinal, "Autorizado");

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString() + " ESTADO:AUTORIZADO";
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(Factibilidad, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoFactibilidad.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }

        private async Task<byte[]> GenerarListadoAsync(List<vfactibilidades> Factibilidad, string FILTRO)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                // Ajustar márgenes
                document.SetMargins(50, 50, 70, 50);

                // Definir el tamaño de la fuente
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;
                float fontSize7 = 7;
                float fontSize5 = 5;

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    return null; // Si no hay logo, no generamos el PDF
                }

                // Agregar el logo
                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);
                imagen.ScaleToFit(100, 70);
                imagen.SetFixedPosition(1, 20, 670);
                document.Add(imagen);

                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                DeviceRgb ColordeReporte = new DeviceRgb(color.Red, color.Green, color.Blue);



                // Crear una tabla con una columna
                Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                // Agregar los encabezados de esta tabla en particular
                Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell);

                Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell2);

                Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell3);

                // Se crea un contenedor al que se agrega la tabla y después se agrega el contenedor al documento
                //  Div divEnc = new Div().Add(tableEncabezado);
                // divEnc.SetFixedPosition(160, 680, 450); // X, Y, Width (ajustar según sea necesario)

                document.Add(tableEncabezado);
                // Definir tamaños de fuente



                // Crear la tabla del título
                Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("Listado de Factibilidades").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                String fechaActual = DateTime.Now.ToLongDateString();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph(FILTRO).SetFont(font).SetFontSize(fontSize5).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize7).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));


                // Agregar el título al documento
                //  Div divTit = new Div().Add(tableTitulo).SetFixedPosition(20, 640, 600);
                document.Add(tableTitulo);

                // Crear la tabla para el listado de solicitudes
                Table table = new Table(UnitValue.CreatePointArray(new float[] { 40, 60, 150, 150, 70 }))
                    .SetMarginLeft(10)
                    .SetMarginRight(10)
                    .SetMarginTop(10)
                    .UseAllAvailableWidth();

                // Encabezados
                Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(font).SetFontSize(fontSize7).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NO")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("SOLICITTUD")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("FECHA INSPECCION")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("TIPO VERIFICADO")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("ESTADO")));

                int totalRegistros = Factibilidad.Count;
                var conteoPorEstado = Factibilidad.GroupBy(s => s.Estado)
                                                 .Select(g => new { Estado = g.Key, Conteo = g.Count() })
                                                 .ToList();
                // Llenar las filas con los datos
                foreach (var factibilidad in Factibilidad)
                {


                    table.AddCell(new Cell().Add(new Paragraph(factibilidad.ID_Factibilidades.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(factibilidad.ID_Solicitud.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(factibilidad.Fecha_Inspeccion.ToShortDateString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(factibilidad.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(factibilidad.Estado).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

                    table.StartNewRow();
                }
                document.Add(table);

                Table resumenTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
                resumenTable.AddHeaderCell(new Cell(1, 2).Add(new Paragraph("Resumen").SetFont(font).SetFontSize(fontSize7).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBackgroundColor(ColordeReporte).SetFontColor(ColorConstants.WHITE));
                resumenTable.AddCell(new Cell().Add(new Paragraph("Total de Registros:").SetFont(font).SetFontSize(fontSize7)));
                resumenTable.AddCell(new Cell().Add(new Paragraph(totalRegistros.ToString()).SetFont(font).SetFontSize(fontSize7)));

                // Agregar la tabla de resumen al documento
                document.Add(resumenTable);

                // **Tabla de resumen (Conteo por Estado)**
                Table estadoTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
                estadoTable.AddHeaderCell(new Cell(1, 2).Add(new Paragraph("Conteo por Estado").SetFont(font).SetFontSize(fontSize7).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBackgroundColor(ColordeReporte).SetFontColor(ColorConstants.WHITE));

                // Añadir las filas del conteo por estado
                foreach (var item in conteoPorEstado)
                {
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Estado).SetFont(font).SetFontSize(fontSize7)));
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Conteo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                }

                // Agregar la tabla de conteo por estado al documento
                document.Add(estadoTable);

                // Agregar la tabla al documento

                document.Close();

                // Retornar el PDF como un arreglo de bytes
                return ms.ToArray();
            }
        }
    }
}