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
using AQUA_CORE.ViewsModels;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using AQUA_CORE.Servicios.solicitudes;

namespace AQUA_CORE.Controllers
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
        private readonly IRepositorioSolicitudUsuario _repositorioSolicitud;

        private readonly IRepositorioRegimenFiscal _repositorioRegimenFiscal;
        private readonly IRepositorioEstados _repositorioEstados;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
        private readonly IRepositorioTipoIvas _repositorioTipoIva;
        private readonly IRepositorioPaises _repositorioPaises;
        private readonly IRepositorioMoneda _repositorioMoneda;
        private readonly IRepositorioUsuario _repositoriousuario;
        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;
        private readonly IRepositorioColonias _repositorioColonias;
        private readonly IRepositorioMunicipio _repositorioMunicipio;
        private readonly IRepositorioTipoContrato _repositoriotipocontrato;
        private readonly IRepositorioComunidades _repositoriocomunidades;
        private readonly IRepositorioEstadopredio _repositorioestadoredio;
        private readonly IRepositorioRegion _repositorioregion;
        private readonly IRepositorioRutas _repositoriorutas;
        private readonly IRepositorioCalle _repositoriocalle;

        public FactibilidadesController(
             IFactibilidadRepositorio repositorioFactibilidad,
             IRespositorioDatosEmpresa datosEmpresaService,
             IPdfServicioCatalogo pdfService,
             IRepositorioTipoUsuario repositoriotipousuario,
             IRepositorioBrigada repositorioBrigada,
             IRepositorioSolicitudUsuario repositorioSolicitudUsuario,
             IRepositorioDiametro repositorioDiametro,
             IRepositoriofuenteAbastecimiento repositoriofuenteAbaste,
             IRepositorioSolicitudUsuario repositorioSolicitud,
             IRepositorioUsuario repositoriousuario,
             IRepositorioRegimenFiscal repositorioRegimenFiscal,
             IRepositorioTipoContrato repositoriotipocontrato,
             IRepositorioEstados repositorioEstados,
             IRepositorioMetodoPago repositorioMetodoPago,
             IRepositorioFormaPago repositorioFormaPago,
             IRepositorioCondicionesPago repositorioCondicionesPago,
             IRepositorioTipoIvas repositorioTipoIva,
             IRepositorioPaises repositorioPaises,
             IRepositorioMoneda repositorioMoneda,
             IRepositorioUsoCFDI repositorioUsoCFDI,
             IRepositorioColonias repositorioColonias,
             IRepositorioMunicipio repositorioMunicipio,
             IRepositorioComunidades repositoriocomunidades,
             IRepositorioEstadopredio repositorioestadoredio,
             IRepositorioRegion repositorioregion,
             IRepositorioRutas repositoriorutas,
             IRepositorioCalle repositoriocalle)
        {
            _repositorioFactibilidad = repositorioFactibilidad;
            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositoriotipousuario = repositoriotipousuario;
            _repositorioBrigada = repositorioBrigada;
            _repositorioSolicitudUsuario = repositorioSolicitudUsuario;
            _repositorioDiametro = repositorioDiametro;
            _repositoriofuenteAbaste = repositoriofuenteAbaste;
            _repositorioSolicitud = repositorioSolicitud;
            _repositoriotipocontrato = repositoriotipocontrato;
            _repositorioRegimenFiscal = repositorioRegimenFiscal;
            _repositorioEstados = repositorioEstados;
            _repositorioMetodoPago = repositorioMetodoPago;
            _repositorioFormaPago = repositorioFormaPago;
            _repositorioCondicionesPago = repositorioCondicionesPago;
            _repositorioTipoIva = repositorioTipoIva;
            _repositorioPaises = repositorioPaises;
            _repositorioMoneda = repositorioMoneda;
            _repositorioUsoCFDI = repositorioUsoCFDI;
            _repositorioColonias = repositorioColonias;
            _repositorioMunicipio = repositorioMunicipio;
            _repositoriocomunidades = repositoriocomunidades;
            _repositorioestadoredio = repositorioestadoredio;
            _repositorioregion = repositorioregion;
            _repositoriorutas = repositoriorutas;
            _repositoriocalle = repositoriocalle;
        }

        [HttpGet("Factibilidades/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            try
            {
                var factibilidades = await _repositorioFactibilidad.ObtenerListadoAsyncv();

                Console.WriteLine($"Registros obtenidos de vfactibilidades: {factibilidades.Count()}");

                if (!factibilidades.Any())
                {
                    ViewBag.Message = "No hay factibilidades registradas en el sistema.";
                }

                int pageSize = 10;
                int pageNumber = page ?? 1;

                var pagedFactibilidades = factibilidades
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = pageNumber;
                ViewBag.TotalPages = (int)Math.Ceiling(factibilidades.Count() / (double)pageSize);

                return View(pagedFactibilidades);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en Index: {ex.Message}");
                ViewBag.Error = "Error al cargar las factibilidades";
                return View(new List<vfactibilidades>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create(int IDSolicitud)
        {
            try
            {
                var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(IDSolicitud);
                if (solicitud == null)
                {
                    TempData["Error"] = "La solicitud especificada no existe.";
                    return RedirectToAction("Index", "Solicitudes");
                }

                bool existeFactibilidad = await _repositorioFactibilidad.ExisteFactibilidadParaSolicitud(IDSolicitud);

                if (existeFactibilidad)
                {
                    var factibilidadExistente = await ObtenerFactibilidadPorSolicitudId(IDSolicitud);
                    if (factibilidadExistente != null)
                    {
                        TempData["Warning"] = "Ya existe una factibilidad para esta solicitud. Redirigiendo a edición.";
                        return RedirectToAction("Edit", new { id = factibilidadExistente.ID_Factibilidades });
                    }
                    else
                    {
                        TempData["Error"] = "Ya existe una factibilidad para esta solicitud, pero no se pudo encontrar.";
                        return RedirectToAction("Index", "Solicitudes");
                    }
                }

                Factibilidad factibilidad = new Factibilidad
                {
                    ID_Solicitud = IDSolicitud,
                    Fecha_Inspeccion = DateTime.Today,
                    Estado = "Activo"
                };

                await CargarViewBags();
                return View(factibilidad);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al verificar factibilidad: {ex.Message}";
                return RedirectToAction("Index", "Solicitudes");
            }
        }

        private async Task<Factibilidad> ObtenerFactibilidadPorSolicitudId(int idSolicitud)
        {
            try
            {
                var todasFactibilidades = await _repositorioFactibilidad.ObtenerListadoAsync();
                return todasFactibilidades.FirstOrDefault(f => f.ID_Solicitud == idSolicitud);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener factibilidad por solicitud: {ex.Message}");
                return null;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(Factibilidad factibilidad)
        {
            try
            {
                if (!factibilidad.ID_Solicitud.HasValue)
                {
                    ModelState.AddModelError("ID_Solicitud", "La solicitud es requerida");
                    await CargarViewBags();
                    return View(factibilidad);
                }

                factibilidad.Estado = "Activo";
                factibilidad.ID_Diametro_Toma ??= 1;

                await _repositorioFactibilidad.CrearAsync(factibilidad);

                TempData["Success"] = "Factibilidad creada exitosamente";
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ID_Solicitud", ex.Message);
                await CargarViewBags();
                return View(factibilidad);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear la factibilidad: " + ex.Message);
                await CargarViewBags();
                return View(factibilidad);
            }
        }

        private async Task CargarViewBags()
        {
            ViewBag.ID_Brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.ID_Tipo_Verificado = await _repositoriotipousuario.ObtenerListado();
            ViewBag.ID_Diametro_Toma = await _repositorioDiametro.ObtenerListado();
            ViewBag.ID_FuenteAbastecimiento = await _repositoriofuenteAbaste.ObtenerListado();
        }

        // ===========================
        //  🔧 SOLO CAMBIADO: GET Edit
        // ===========================
        [HttpGet("Factibilidades/Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            // 1) Intenta cargar como ID_Factibilidades (lo normal)
            var factibilidad = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

            // 2) Si no existe, prueba si el id es un ID_Solicitud
            if (factibilidad == null)
            {
                var porSolicitud = await ObtenerFactibilidadPorSolicitudId(id);
                if (porSolicitud == null)
                {
                    TempData["Error"] = $"No existe factibilidad con Id {id} ni asociada a la solicitud {id}.";
                    return RedirectToAction("Index", "Solicitudes");
                }

                // Evita bucle: si el id recibido ya es el ID_Factibilidades, no redirijas, usa el modelo.
                if (porSolicitud.ID_Factibilidades == id)
                {
                    factibilidad = porSolicitud;
                }
                else
                {
                    // Era efectivamente un ID de solicitud distinto → redirige a la URL canónica
                    return RedirectToAction(nameof(Edit), new { id = porSolicitud.ID_Factibilidades });
                }
            }

            await CargarViewBags();
            return View(factibilidad);
        }

        // ===========================================
        //  ▶️ OPCIONAL: entrar por ID de Solicitud
        // ===========================================
        [HttpGet("Factibilidades/EditarPorSolicitud/{idSolicitud:int}")]
        public async Task<IActionResult> EditarPorSolicitud(int idSolicitud)
        {
            var fact = await _repositorioFactibilidad.ObtenerListadoAsync();
            var factDeEstaSolicitud = fact.FirstOrDefault(f => f.ID_Solicitud == idSolicitud);

            if (factDeEstaSolicitud == null)
            {
                // si no existe, manda a crearla para esa solicitud
                return RedirectToAction("Create", new { IDSolicitud = idSolicitud });
            }

            // carga combos
            ViewBag.ID_Tipo_Verificado = await _repositoriotipousuario.ObtenerListado();
            ViewBag.ID_Brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.ID_Diametro_Toma = await _repositorioDiametro.ObtenerListado();
            ViewBag.ID_FuenteAbastecimiento = await _repositoriofuenteAbaste.ObtenerListado();

            return View("Edit", factDeEstaSolicitud);
        }

        [HttpPost("Factibilidades/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Factibilidad factibilidad)
        {
            if (id != factibilidad.ID_Factibilidades)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await CargarViewBags();
                return View(factibilidad);
            }

            try
            {
                factibilidad.Estado = "Activo";
                await _repositorioFactibilidad.ModificarAsync(factibilidad);

                TempData["Success"] = "Factibilidad actualizada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar la factibilidad: " + ex.Message);
                await CargarViewBags();
                return View(factibilidad);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var Factibilidad = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

            var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync((int)Factibilidad.ID_Tipo_Verificado);
            var brigada = await _repositorioBrigada.ObtenerDetalleAsyncint((int)Factibilidad.ID_Brigada);
            var diametro = await _repositorioDiametro.ObtenerDetalleAsync((int)Factibilidad.ID_Diametro_Toma);
            var fuente = await _repositoriofuenteAbaste.ObtenerDetalleAsynci((int)Factibilidad.ID_FuenteAbastecimiento);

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
            IEnumerable<Factibilidad> enumerableAlgoritmos = await _repositorioFactibilidad.ObtenerListadoAsync();
            List<Factibilidad> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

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

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioFactibilidad.Activar(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> PedirFechas()
        {
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),
                Fechafinal = DateTime.Now
            };

            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> PedirFechas(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                List<vfactibilidades> Factibilidad = (List<vfactibilidades>)await _repositorioFactibilidad.ObtenerListadovfechas(intervalo.Fechainicio, intervalo.Fechafinal);

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString();
                byte[] pdfBytes = await GenerarListadoAsync(Factibilidad, TITULODELFILTRO);

                return File(pdfBytes, "application/pdf", "ListadoFactibilidades.pdf");
            }

            return View(intervalo);
        }

        [HttpGet]
        public async Task<IActionResult> PedirFechasAutorizado()
        {
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),
                Fechafinal = DateTime.Now
            };

            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> PedirFechasAutorizado(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                List<vfactibilidades> Factibilidad = (List<vfactibilidades>)await _repositorioFactibilidad.ObtenerListadovfechasyestado(intervalo.Fechainicio, intervalo.Fechafinal, "Autorizado");

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString() + " ESTADO:AUTORIZADO";
                byte[] pdfBytes = await GenerarListadoAsync(Factibilidad, TITULODELFILTRO);

                return File(pdfBytes, "application/pdf", "ListadoFactibilidad.pdf");
            }

            return View(intervalo);
        }

        [HttpGet]
        public async Task<IActionResult> PedirFechasRechazado()
        {
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),
                Fechafinal = DateTime.Now
            };

            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> PedirFechasRechazado(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                List<vfactibilidades> Factibilidad = (List<vfactibilidades>)await _repositorioFactibilidad.ObtenerListadovfechasyestado(intervalo.Fechainicio, intervalo.Fechafinal, "Autorizado");

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString() + " ESTADO:AUTORIZADO";
                byte[] pdfBytes = await GenerarListadoAsync(Factibilidad, TITULODELFILTRO);

                return File(pdfBytes, "application/pdf", "ListadoFactibilidad.pdf");
            }

            return View(intervalo);
        }

        private async Task<byte[]> GenerarListadoAsync(List<vfactibilidades> Factibilidad, string FILTRO)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                document.SetMargins(50, 50, 70, 50);

                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;
                float fontSize7 = 7;
                float fontSize5 = 5;

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    return null;
                }

                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);
                imagen.ScaleToFit(100, 70);
                imagen.SetFixedPosition(1, 20, 670);
                document.Add(imagen);

                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                DeviceRgb ColordeReporte = new DeviceRgb(color.Red, color.Green, color.Blue);

                Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell);

                Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell2);

                Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell3);

                document.Add(tableEncabezado);

                Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("Listado de Factibilidades").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                String fechaActual = DateTime.Now.ToLongDateString();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph(FILTRO).SetFont(font).SetFontSize(fontSize5).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize7).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));

                document.Add(tableTitulo);

                Table table = new Table(UnitValue.CreatePointArray(new float[] { 40, 60, 150, 150, 70 }))
                    .SetMarginLeft(10)
                    .SetMarginRight(10)
                    .SetMarginTop(10)
                    .UseAllAvailableWidth();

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
                document.Add(resumenTable);

                Table estadoTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
                estadoTable.AddHeaderCell(new Cell(1, 2).Add(new Paragraph("Conteo por Estado").SetFont(font).SetFontSize(fontSize7).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBackgroundColor(ColordeReporte).SetFontColor(ColorConstants.WHITE));

                foreach (var item in conteoPorEstado)
                {
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Estado).SetFont(font).SetFontSize(fontSize7)));
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Conteo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                }

                document.Add(estadoTable);

                document.Close();

                return ms.ToArray();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GenerarFactibilidadPDf(int id)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                document.SetMargins(30, 50, 60, 20);

                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    return null;
                }

                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);

                imagen.ScaleToFit(130, 90);
                imagen.SetFixedPosition(1, 20, 680);

                document.Add(imagen);
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);

                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;

                Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);

                Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell);
                Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell2);
                Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell3);
                Div divEnc = new Div().Add(tableEncabezado);
                divEnc.SetFixedPosition(160, 700, 450);
                document.Add(divEnc);

                Table tablatitulo = new Table(UnitValue.CreatePointArray(new float[] { 600 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);

                tablatitulo.SetMarginTop(80f);
                var Factibilidad = await _repositorioFactibilidad.ObtenerDetalleAsync(id);

                var solicitud = await _repositorioSolicitud.ObtenerDetallevAsync((int)Factibilidad.ID_Solicitud);

                if (solicitud == null)
                {
                    return NotFound("No se encontró el registro de solicitud con el ID proporcionado.");
                }

                var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync((int)Factibilidad.ID_Tipo_Verificado);
                var brigada = await _repositorioBrigada.ObtenerDetalleAsyncint((int)Factibilidad.ID_Brigada);
                var diametro = await _repositorioDiametro.ObtenerDetalleAsync((int)Factibilidad.ID_Diametro_Toma);
                var fuente = await _repositoriofuenteAbaste.ObtenerDetalleAsynci((int)Factibilidad.ID_FuenteAbastecimiento);
                var estadopredio = await _repositorioestadoredio.ObtenerDetalleAsync(solicitud.IDEstadoPredio);
                var regimenfiscal = await _repositorioRegimenFiscal.ObtenerDetalleAsync(solicitud.IDRegimenFiscal);
                var calle = await _repositoriocalle.ObtenerDetalleAsync(solicitud.id_calle);
                var colonia = await _repositorioColonias.ObtenerDetalleAsync(solicitud.IDColonia);
                var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(solicitud.IDComunidad);
                var municipio = await _repositorioMunicipio.ObtenerDetalleAsync(solicitud.IDMunicipio);
                var pais = await _repositorioPaises.ObtenerDetalleAsync(solicitud.IDPais);
                var estado = await _repositorioEstados.ObtenerDetalleAsync(solicitud.IDEstado);
                var moneda = await _repositorioMoneda.ObtenerDetalleAsync(solicitud.IDMoneda);
                var metododepago = await _repositorioMetodoPago.ObtenerDetalleAsync(solicitud.IDMetodoPago);
                var formadepago = await _repositorioFormaPago.ObtenerDetalleAsync(solicitud.IDFormaPago);
                var IVA = await _repositorioTipoIva.ObtenerDetalleAsync(solicitud.IDTipoIVA);
                var tipocontrato = await _repositoriotipocontrato.ObtenerDetalleAsync(solicitud.IDTipoContrato);
                var condicionesdepago = await _repositorioCondicionesPago.ObtenerDetalleAsync(solicitud.IDCondicionesPago);

                Cell celdatitulo = new Cell().Add(new Paragraph("Factibilidad NO " + Factibilidad.ID_Factibilidades)).SetBorder(Border.NO_BORDER);
                celdatitulo.SetFont(font);
                celdatitulo.SetFontSize(fontSize: 7);
                celdatitulo.SetBold();
                celdatitulo.SetTextAlignment(TextAlignment.CENTER);
                celdatitulo.SetBackgroundColor(ColordeReporte);
                celdatitulo.SetFontColor(new DeviceRgb(255, 255, 255));

                tablatitulo.AddHeaderCell(celdatitulo);
                document.Add(tablatitulo);

                Table tablaFactibilidadd = new Table(UnitValue.CreatePercentArray(new float[] { 3, 7 })).UseAllAvailableWidth().SetPadding(5f);
                tablaFactibilidadd.SetMarginTop(20f).SetWidth(UnitValue.CreatePercentValue(80));
                tablaFactibilidadd.SetHorizontalAlignment(HorizontalAlignment.CENTER);

                tablaFactibilidadd.AddCell(new Cell(1, 4).Add(new Paragraph("")).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("1. Fecha de Inspección:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(Factibilidad.Fecha_Inspeccion.ToString()).SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("2. Tipo Verificado:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(tipousuario.Descripcion).SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("3. Capacidad Alberca:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(Factibilidad.Capacidad_Alberca.ToString()).SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("4. Capacidad Cisterna:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(Factibilidad.Capacidad_Cisterna.HasValue ? Factibilidad.Capacidad_Cisterna.ToString() : "N/A").SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("5. Capacidad Tinaco:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(Factibilidad.Capacidad_Tinaco.ToString()).SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("6. Derivación:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(Factibilidad.Derivacion.ToString()).SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("7. Fecha de Visita:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(Factibilidad.Visita.HasValue ? Factibilidad.Visita.Value.ToString("dd/MM/yyyy") : "N/A").SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("8. Fecha de Visita 2:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(Factibilidad.Visitas_2.HasValue ? Factibilidad.Visitas_2.Value.ToString("dd/MM/yyyy") : "N/A").SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                   new Paragraph("9. Brigada:").SetBold().SetFontSize(8)
               ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(brigada.NOMBRE).SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("10. Observaciones:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell(1, 5).Add(
                    new Paragraph(Factibilidad.Observaciones != null ? Factibilidad.Observaciones : "N/A").SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph("11. Diámetro Toma:").SetBold().SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));
                tablaFactibilidadd.AddCell(new Cell().Add(
                    new Paragraph(diametro.Descripcion).SetFontSize(8)
                ).SetBorder(Border.NO_BORDER));

                document.Add(tablaFactibilidadd);

                Table tablaSolicitudes = new Table(UnitValue.CreatePercentArray(new float[] { 3, 3, 3, 3 })).UseAllAvailableWidth().SetPadding(5f);
                tablaSolicitudes.SetMarginTop(20f).SetWidth(UnitValue.CreatePercentValue(80));
                tablaSolicitudes.SetHorizontalAlignment(HorizontalAlignment.CENTER);

                tablaSolicitudes.AddCell(new Cell(1, 4).Add(
                     new Paragraph("Número de Solicitud: " + Factibilidad.ID_Solicitud.ToString())
                    .SetBold()
                    .SetFontSize(10)
                    .SetTextAlignment(TextAlignment.CENTER)
                ).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell(1, 4).Add(new Paragraph("")).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Nombre del Propietario:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.NombrePropietario ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Parentesco:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Parentesco ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Solicitado por:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.SolicitadoPor).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Comunidad:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(comunidad.comunidad).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Estado del Predio:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(estadopredio.Descripcion).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Tipo de Usuario:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(tipousuario.Descripcion.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Tipo de Contrato:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                try
                { tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(tipocontrato.Descripcion).SetFontSize(8)).SetBorder(Border.NO_BORDER)); }
                catch (Exception ex)
                {
                    tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("").SetFontSize(8)).SetBorder(Border.NO_BORDER));
                }


                    tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Referencias:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Referencias ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Fecha de Solicitud:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Fecha.ToString("dd/MM/yyyy")).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Fecha Compromiso:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.FechaCompromiso.ToString("dd/MM/yyyy")).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Régimen Fiscal:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(regimenfiscal.Descripcion.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Calle:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(calle.Nombre.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Número Exterior:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.NoExt ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Número Interior:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.NoInt ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Colonia:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(colonia.NomAsentamiento.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Municipio:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Municipio).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Código Postal:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.CP ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Estado:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(estado.Estado.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("País:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(pais.Pais.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Moneda:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(moneda.Descripcion.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Forma de Pago:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(formadepago.Descripcion.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Método de Pago:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(metododepago.Descripcion.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Condiciones de Pago:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(condicionesdepago.Descripcion.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Teléfono 1:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Telefonouno ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Teléfono 2:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Telefonodos ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("RFC:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.RFC ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Tipo de IVA:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(IVA.Descripcion.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Región:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Region ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Ruta:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Ruta ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Manzana:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Manzana.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Lote:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Lote.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Ubicación:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.Ubicacion ?? "N/A").SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Latitud:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.latitud.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph("Longitud:").SetBold().SetFontSize(8)).SetBorder(Border.NO_BORDER));
                tablaSolicitudes.AddCell(new Cell().Add(new Paragraph(solicitud.longitud.ToString()).SetFontSize(8)).SetBorder(Border.NO_BORDER));

                document.Add(tablaSolicitudes);

                document.Close();
                byte[] pdfBytes = ms.ToArray();
                return File(pdfBytes, "application/pdf", "Factibilidad para solictud No " + id + ".pdf");
            }
        }
    }
}
