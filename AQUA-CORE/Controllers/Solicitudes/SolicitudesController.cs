using AQUA_CORE.Models;
using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Models.Solicitud;
using AQUA_CORE.Servicios;
using iText.Commons.Utils;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Colorspace;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Mvc;
using SIAAPI.Reportes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Solicitudes
{
    public class SolicitudesController : Controller
    {
        private readonly IRepositorioSolicitudUsuario _repositorioSolicitud;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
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
        private readonly IRepositorioTipoUsuario _repositoriotipousuario;
        private readonly IRepositorioTipoContrato _repositoriotipocontrato;
        private readonly IRepositorioComunidades _repositoriocomunidades;
        private readonly IRepositorioEstadopredio _repositorioestadoredio;
        private readonly IRepositorioRegion _repositorioregion;
        private readonly IRepositorioRutas _repositoriorutas;
        private readonly IRepositorioCalle _repositoriocalle;

        public SolicitudesController(IRepositorioSolicitudUsuario repositorioSolicitud, IPdfServicioCatalogo pdfService, IRespositorioDatosEmpresa datosEmpresaService,
            IRepositorioRegimenFiscal repositorioRegimenFiscal, IRepositorioEstados repositorioEstados, IRepositorioMetodoPago repositorioMetodoPago,
            IRepositorioFormaPago repositorioFormaPago, IRepositorioCondicionesPago repositorioCondicionesPago, IRepositorioTipoIvas repositorioTipoIva,
            IRepositorioPaises repositorioPaises, IRepositorioMoneda repositorioMoneda, IRepositorioUsuario repositorioUsuarios, IRepositorioUsoCFDI repositorioUsoCFDI, IRepositorioColonias repositorioColonias,
            IRepositorioMunicipio repositorioMunicipio, IRepositorioTipoUsuario repositoriotipousuario, IRepositorioTipoContrato repositoriotipocontrato, IRepositorioComunidades repositoriocomunidades, IRepositorioEstadopredio repositorioestadoredio,
            IRepositorioRegion repositorioregion, IRepositorioRutas repositoriorutas, IRepositorioCalle repositoriocalle)
        {
            _repositorioSolicitud = repositorioSolicitud;
            _datosEmpresaService = datosEmpresaService;
            _repositorioRegimenFiscal = repositorioRegimenFiscal;
            _repositorioEstados = repositorioEstados;
            _repositorioMetodoPago = repositorioMetodoPago;
            _repositorioFormaPago = repositorioFormaPago;
            _repositorioCondicionesPago = repositorioCondicionesPago;
            _repositorioTipoIva = repositorioTipoIva;
            _repositorioPaises = repositorioPaises;
            _repositorioMoneda = repositorioMoneda;
            _repositoriousuario = repositorioUsuarios;
            _repositorioUsoCFDI = repositorioUsoCFDI;
            _pdfService = pdfService;
            _repositorioColonias = repositorioColonias;
            _repositorioMunicipio = repositorioMunicipio;
            _repositoriotipousuario = repositoriotipousuario;
            _repositoriotipocontrato = repositoriotipocontrato;
            _repositoriocomunidades = repositoriocomunidades;
            _repositorioestadoredio = repositorioestadoredio;
            _repositorioregion = repositorioregion;
            _repositoriorutas = repositoriorutas;
            _repositoriocalle = repositoriocalle;
        }

        [HttpGet("Solicitudes/Index")]
        public async Task<IActionResult> Index(int? page)
        {
            var solicitudes = await _repositorioSolicitud.ObtenerListadov();

            int pageSize = 10;
            int pageNumber = page ?? 1;

            var pagedSolicitudes = solicitudes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(solicitudes.Count() / (double)pageSize);

            return View(pagedSolicitudes);
        }

        // GET: Solicitudes/Create
        public async Task<IActionResult> Create()
        {
            var listaregimen = await _repositorioRegimenFiscal.ObtenerListado();
            ViewBag.IDRegimenFiscal = listaregimen;

            var listaestado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDEstado = listaestado;

            var listaMetodoPago = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.IDMetodoPago = listaMetodoPago;

            var listaformapago = await _repositorioFormaPago.ObtenerListado();
            ViewBag.IDFormaPago = listaformapago;

            var listacondicionespago = await _repositorioCondicionesPago.ObtenerListado();
            ViewBag.IDCondicionesPago = listacondicionespago;

            var listatipoiva = await _repositorioTipoIva.ObtenerListado();
            ViewBag.IDTipoIVA = listatipoiva;

            var listaPaises = await _repositorioPaises.ObtenerListado();
            ViewBag.IDPais = listaPaises;

            var listaamoneda = await _repositorioMoneda.ObtenerListadoAsync();
            ViewBag.IDMoneda = listaamoneda;

            var listauso = await _repositorioUsoCFDI.ObtenerListado();
            ViewBag.IDUsoCFDI = listauso;

            var colonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDColonia = colonia;

            var municipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDMunicipio = municipio;

            var usuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.IDTipoUsuario = usuario;

            var contrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.IDTipoContrato = contrato;

            var comunidades = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDComunidad = comunidades;

            var estadopredio = await _repositorioestadoredio.ObtenerListado();
            ViewBag.IDEstadoPredio = estadopredio;

            var calle = await _repositoriocalle.ObtenerListado();
            ViewBag.id_calle = calle;

            return View();
        }

        // POST: Solicitudes/Create
        [HttpPost]
        public async Task<IActionResult> Create(Solicitud solicitud)
        {

            solicitud.Status = "Activo";
            if (solicitud.cuentaContable == "")
            {
                solicitud.cuentaContable = "?";
            }
            if (solicitud.Telefonouno == null)
            {
                solicitud.Telefonouno = "";
            }
            if (solicitud.Telefonodos == null)
            {
                solicitud.Telefonodos = "";
            }

            if (solicitud.solicitadopor == null)
            {
                solicitud.solicitadopor = "";
            }

            if (solicitud.parentesco == null)
            {
                solicitud.parentesco = "";
            }

            await _repositorioSolicitud.CrearAsync(solicitud);

            return RedirectToAction("Index");
        }

        // GET: Solicitudes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            ViewBag.IDRegimenFiscal = await _repositorioRegimenFiscal.ObtenerListado();
            ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDMetodoPago = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.IDFormaPago = await _repositorioFormaPago.ObtenerListado();
            ViewBag.IDCondicionesPago = await _repositorioCondicionesPago.ObtenerListado();
            ViewBag.IDTipoIVA = await _repositorioTipoIva.ObtenerListado();
            ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            ViewBag.IDMoneda = await _repositorioMoneda.ObtenerListadoAsync();
            ViewBag.IDUsoCFDI = await _repositorioUsoCFDI.ObtenerListado();
            ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDTipoUsuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.IDTipoContrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDEstadoPredio = await _repositorioestadoredio.ObtenerListado();
            ViewBag.id_calle = await _repositoriocalle.ObtenerListado();


            return View(solicitud);
        }

        // POST: Solicitudes/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Solicitud solicitud)
        {

            if (solicitud.cuentaContable == "")
            {
                solicitud.cuentaContable = "?";
            }
            if (solicitud.Telefonouno == null)
            {
                solicitud.Telefonouno = "";
            }
            if (solicitud.Telefonodos == null)
            {
                solicitud.Telefonodos = "";
            }

            if (solicitud.NoInt == null)
            {
                solicitud.NoInt = "";
            }

            if (solicitud.solicitadopor == null)
            {
                solicitud.solicitadopor = "";
            }

            if (solicitud.parentesco == null)
            {
                solicitud.parentesco = "";
            }

            ViewBag.IDRegimenFiscal = await _repositorioRegimenFiscal.ObtenerListado();
            ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDMetodoPago = await _repositorioMetodoPago.ObtenerListado();
            ViewBag.IDFormaPago = await _repositorioFormaPago.ObtenerListado();
            ViewBag.IDCondicionesPago = await _repositorioCondicionesPago.ObtenerListado();
            ViewBag.IDTipoIVA = await _repositorioTipoIva.ObtenerListado();
            ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            ViewBag.IDMoneda = await _repositorioMoneda.ObtenerListadoAsync();
            ViewBag.IDUsoCFDI = await _repositorioUsoCFDI.ObtenerListado();
            ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDTipoUsuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.IDTipoContrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDEstadoPredio = await _repositorioestadoredio.ObtenerListado();



            await _repositorioSolicitud.ModificarAsync(solicitud);
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> AsignarUbicacion(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            ViewBag.idregion = await _repositorioregion.ObtenerListado();
            ViewBag.id_ruta = await _repositoriorutas.ObtenerListado();

            return View(solicitud);
        }

        // POST: Solicitudes/Edit/5
        [HttpPost]
        public async Task<IActionResult> AsignarUbicacion(int id, Solicitud solicitud)
        {


            await _repositorioSolicitud.AsignarUbicacionAsync(solicitud);
            return RedirectToAction("Index");
        }

        // GET: Solicitudes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            var metododepago = await _repositorioMetodoPago.ObtenerDetalleAsync(solicitud.IDMetodoPago);
            var formadepago = await _repositorioFormaPago.ObtenerDetalleAsync(solicitud.IDFormaPago);
            var regimenfiscal = await _repositorioRegimenFiscal.ObtenerDetalleAsync(solicitud.IDRegimenFiscal);
            var estados = await _repositorioEstados.ObtenerDetalleAsync(solicitud.IDEstado);
            var moneda = await _repositorioMoneda.ObtenerDetalleAsync(solicitud.IDMoneda);
            var condicionesdepago = await _repositorioCondicionesPago.ObtenerDetalleAsync(solicitud.IDCondicionesPago);
            var IVA = await _repositorioTipoIva.ObtenerDetalleAsync(solicitud.IDTipoIVA);
            var pais = await _repositorioPaises.ObtenerDetalleAsync(solicitud.IDPais);
            var colonia = await _repositorioColonias.ObtenerDetalleAsync(solicitud.IDColonia);
            var municipio = await _repositorioMunicipio.ObtenerDetalleAsync(solicitud.IDMunicipio);
            var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync(solicitud.IDTipoUsuario);
            var tipocontrato = await _repositoriotipocontrato.ObtenerDetalleAsync(solicitud.IDTipoContrato);
            var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(solicitud.IDComunidad);
            var estadopredio = await _repositorioestadoredio.ObtenerDetalleAsync(solicitud.IDEstadoPredio);
            var Region = await _repositorioregion.ObtenerDetalleAsync(solicitud.idregion);
            var Ruta = await _repositoriorutas.ObtenerDetalleAsync(solicitud.id_ruta);
            var calle = await _repositoriocalle.ObtenerDetalleAsync(solicitud.id_calle);



            ViewBag.metododepago = metododepago.Descripcion;
            ViewBag.formapago = formadepago.Descripcion;
            ViewBag.regimenfiscal = regimenfiscal.Descripcion;
            ViewBag.estados = estados.Estado;
            ViewBag.moneda = moneda.ClaveMoneda;
            ViewBag.condicionesdepago = condicionesdepago.Descripcion;
            ViewBag.IVA = IVA.Descripcion;
            ViewBag.pais = pais.Pais;
            ViewBag.colonia = colonia.NomAsentamiento;
            ViewBag.municipio = municipio.Descripcion;
            ViewBag.tipousuario = tipousuario.Descripcion;
            ViewBag.tipocontrato = tipocontrato.Descripcion;
            ViewBag.comunidad = comunidad.comunidad;
            ViewBag.estadopredio = estadopredio.Descripcion;
            if (Region == null)
            {
                ViewBag.Region = "";
            }
            else
            {
                ViewBag.Region = Region.Region;
            }
            if (Ruta == null)
            {
                ViewBag.Ruta = "";
            }
            else
            {
                ViewBag.Ruta = Region.Region;
            }


            ViewBag.calle = calle.Nombre;
            ViewData["calle2"] = calle.Nombre;

            if (solicitud == null)
            {
                return NotFound();
            }

            return View(solicitud);
        }

        // GET: Solicitudes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            return View(solicitud);
        }

        // POST: Solicitudes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);

            if (solicitud == null)
            {
                return NotFound();
            }

            await _repositorioSolicitud.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> GenerarReportePDFSolicitudes()
        {
            // Obtener el listado de algoritmos desde el repositorio de forma asíncrona
            IEnumerable<Solicitud> enumerablesolicitudes = await _repositorioSolicitud.ObtenerListado();
            List<Solicitud> listadosolicitudes = enumerablesolicitudes.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadosolicitudes);

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound("No se pudo generar el reporte PDF.");
            }

            // Retornar el PDF
            return File(pdfBytes, "application/pdf", "ReporteSolicitudes.pdf");
        }




        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var solicitudes = await _repositorioSolicitud.ObtenerListado();
                var stream = await _repositorioSolicitud.GenerarCatalogoExcelAsync(solicitudes, datosEmpresa.NombreEmpresa);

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
            await _repositorioSolicitud.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioSolicitud.Activar(id);
            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public async Task<IActionResult> GenerarSolicitudPDf(int id)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                //Ajustar el margen inferior para que no se superoponga con el pié dde página
                document.SetMargins(30, 50, 60, 20);

                // Cargar la fuente
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    // Si el logo no se carga correctamente
                    return null;
                }

                // Cargar la imagen desde el repositorio centralizado de los datos de la empresa
                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);

                // Ajustar la imagen
                imagen.ScaleToFit(100, 70);
                imagen.SetFixedPosition(1, 20, 700);

                // Agregar la imagen al documento
               
                document.Add(imagen);


                // vuelve a copiar la image ahora en esta coordenada
                imagen.ScaleToFit(80, 56);
                imagen.SetFixedPosition(1, 20, 330);
                document.Add(imagen);


                // vuelve a copiar la image ahora en esta coordenada
                imagen.ScaleToFit(80, 56);
                imagen.SetFixedPosition(1, 20, 170);
                document.Add(imagen);
                // Agregar la imagen al documento

                document.Add(imagen);
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);


                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;

                // Crear una tabla con una columna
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


                // CARGAR LOS DATOS DE LA SOLICITUD
                Table tablatitulo = new Table(UnitValue.CreatePointArray(new float[] { 600 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);

                tablatitulo.SetMarginTop(80f);
                var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(id);
                var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync(solicitud.IDTipoUsuario);
                var tipocontrtao = await _repositoriotipocontrato.ObtenerDetalleAsync(solicitud.IDTipoContrato);
                var estadopredio = await _repositorioestadoredio.ObtenerDetalleAsync(solicitud.IDEstadoPredio);
                var regimenfiscal = await _repositorioRegimenFiscal.ObtenerDetalleAsync(solicitud.IDRegimenFiscal);
                var calle = await _repositoriocalle.ObtenerDetalleAsync(solicitud.id_calle);
                var colonia = await _repositorioColonias.ObtenerDetalleAsync(solicitud.IDColonia);
                var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(solicitud.IDComunidad);
                var municipio = await _repositorioMunicipio.ObtenerDetalleAsync(solicitud.IDMunicipio);
                var pais = await _repositorioPaises.ObtenerDetalleAsync(solicitud.IDPais);
                var estado = await _repositorioEstados.ObtenerDetalleAsync(solicitud.IDEstado);

                Cell celdatitulo = new Cell().Add(new Paragraph("SOLICITUD NO " + solicitud.IDSolicitud)).SetBorder(Border.NO_BORDER);
                celdatitulo.SetFont(font);
                celdatitulo.SetFontSize(fontSize: 7);
                celdatitulo.SetBold();
                celdatitulo.SetTextAlignment(TextAlignment.CENTER);
                celdatitulo.SetBackgroundColor(ColordeReporte);
                celdatitulo.SetFontColor(new DeviceRgb(255, 255, 255));

                tablatitulo.AddHeaderCell(celdatitulo);
                document.Add(tablatitulo);
                Table tablaSolicitud = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablaSolicitud.SetMarginTop(20f);
                Paragraph paragraph = new Paragraph()
                    .Add(new Text("Tipo de Usuario: ").SetBold().SetFontSize(fontSize: 6))
                    .Add(new Text(tipousuario.Descripcion))
                    .Add(new Text("          "))
                    .Add(new Text("Tipo de Contrato: ").SetBold().SetFontSize(fontSize: 6))
                    .Add(new Text(tipocontrtao.Descripcion))
                    .Add(new Text("          "))
                    .Add(new Text("Estado del Predio: ").SetBold().SetFontSize(fontSize: 6))
                    .Add(new Text(estadopredio.Descripcion))
                    .Add(new Text("\n"));

                tablaSolicitud.AddCell(new Cell().Add(paragraph).SetFontSize(fontSize: 6).SetBorder(Border.NO_BORDER));
                tablaSolicitud.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Nombre del propietario: ").SetBold())
                        .Add(new Text(solicitud.NombrePropietario))
                      
                        .Add(new Text("          "))
                        .Add(new Text("Solicitado por: ").SetBold())
                        .Add(new Text(solicitud.solicitadopor))
                          .Add(new Text("          "))
                        .Add(new Text("Parentesco: ").SetBold())
                        .Add(new Text(solicitud.parentesco))
                        .Add(new Text("\n"))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                document.Add(tablaSolicitud);

                Table tablaCroquis = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablaCroquis.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Croquis ").SetBold())

                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 5)
                    .SetHorizontalAlignment(HorizontalAlignment.LEFT)
                    .SetBorder(Border.NO_BORDER));
                document.Add(tablaCroquis);


                Table tablaCentral = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablaCentral.SetWidth(UnitValue.CreatePercentValue(90));
                tablaCentral.SetHeight(150);
                tablaCentral.SetHorizontalAlignment(HorizontalAlignment.LEFT);


                Border bordeCuadroCentral = new SolidBorder(ColorConstants.BLACK, 1f);
                tablaCentral.SetBorder(bordeCuadroCentral);


                Table tablaInterna = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);

                for (int i = 0; i < 4; i++)
                {
                    Table tablaPequena = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                    tablaPequena.SetWidth(UnitValue.CreatePercentValue(100));
                    tablaPequena.SetHeight(70);

                    Border bordeTablaPequena = new SolidBorder(ColorConstants.BLACK, 1f);
                    tablaPequena.SetBorder(bordeTablaPequena);

                    tablaPequena.AddCell(new Cell().Add(new Paragraph(" "))
                                      .SetFontSize(10)
                                      .SetBold()
                                      .SetBorder(Border.NO_BORDER));

                    Cell celdaTablaPequena = new Cell().Add(tablaPequena).SetBorder(Border.NO_BORDER);
                    tablaInterna.AddCell(celdaTablaPequena);
                }

                tablaCentral.AddCell(new Cell().Add(tablaInterna).SetBorder(Border.NO_BORDER));

                Table segundaTabla = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                segundaTabla.SetWidth(UnitValue.CreatePercentValue(100));
                segundaTabla.SetHeight(UnitValue.CreatePercentValue(200));
                segundaTabla.SetHorizontalAlignment(HorizontalAlignment.LEFT);
                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("RFC: ").SetBold())
                        .Add(new Text(solicitud.RFC))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Regimen fiscal: ").SetBold())
                        .Add(new Text(regimenfiscal.Descripcion))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Domicilio: ").SetBold())
                        .Add(new Text(calle.Nombre + " " + solicitud.NoExt + " " + solicitud.NoInt))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Referencias: ").SetBold())
                        .Add(new Text(solicitud.Referencias))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Colonia: ").SetBold())
                        .Add(new Text(colonia.NomAsentamiento))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Comunidad: ").SetBold())
                        .Add(new Text(comunidad.comunidad))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Municipio: ").SetBold())
                        .Add(new Text(municipio.Descripcion))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Código Postal: ").SetBold())
                        .Add(new Text(solicitud.CP))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("País: ").SetBold())
                        .Add(new Text(pais.Pais))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Estado: ").SetBold())
                        .Add(new Text(estado.Estado))
                        .Add(new Text("\n\n"))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));


                Table tablaTexto = new Table(UnitValue.CreatePercentArray(new float[] { 1 }))
                 .UseAllAvailableWidth().SetPadding(0).SetMargin(0)
                 .SetBorder(Border.NO_BORDER); // Sin borde para la tabla

                Cell celdatexto = new Cell()
                    .SetBorder(Border.NO_BORDER) // Sin borde para la celda
                    .Add(new Paragraph()
                        .Add(new Text("Al subscribir la presente solicitud, me obligo a cubrir el importe de los materiales y los gastos inherentes para la instalación, así como los correspondientes a Derecho de Conexión. A la vez me obligo a liquidar oportunamente la Cuota que se me asigne conforme a la inspección realizada a mi propiedad y a las tarifas en vigor, así como a la que en lo futuro se aprueben.")
                        .SetFontSize(6)) // Ajusta el tamaño de la fuente directamente aquí
                        .SetFont(font)
                        .SetBold()
                        .SetTextAlignment(TextAlignment.JUSTIFIED))
                    .SetBorder(Border.NO_BORDER); // Sin borde para el párrafo
                Cell celdafirma = new Cell()
                   .SetBorder(Border.NO_BORDER) // Sin borde para la celda
                   .Add(new Paragraph()
                   .Add(new Paragraph("\n____________________\nFirma")
                       .SetFontSize(6)) // Ajusta el tamaño de la fuente directamente aquí
                       .SetFont(font)
                       .SetBold()
                       .SetTextAlignment(TextAlignment.CENTER))
                   .SetBorder(Border.NO_BORDER); // Sin borde para el párrafo

                tablaTexto.AddCell(celdatexto);
                tablaTexto.AddCell(celdafirma);


                Table tablaPrincipal = new Table(UnitValue.CreatePercentArray(new float[] { 250, 350 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablaPrincipal.SetHorizontalAlignment(HorizontalAlignment.CENTER);

                Cell celdaTablaCentral = new Cell().Add(tablaCentral).SetBorder(Border.NO_BORDER);
                tablaPrincipal.AddCell(celdaTablaCentral);

                Cell celdaSegundaTabla = new Cell().Add(segundaTabla).SetBorder(Border.NO_BORDER);
                tablaPrincipal.AddCell(celdaSegundaTabla);

                document.Add(tablaPrincipal);
                document.Add(tablaTexto);

                Table tablaEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);

                Cell cellpunteado = new Cell().Add(new Paragraph("--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------"))
                   .SetFont(font)
                   .SetFontSize(5)
                   .SetBold()
                   .SetTextAlignment(TextAlignment.CENTER)

                   .SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(cellpunteado);

                Cell cellEncabezado = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa))
                    .SetFont(font)
                    .SetFontSize(8)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.RIGHT)

                    .SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(cellEncabezado);

                Cell cellEncabezadoDomicilio = new Cell().Add(new Paragraph(datosEmpresa.DomicilioEmpresa + ", " + datosEmpresa.ColoniaEmpresa + ", " + datosEmpresa.CodPostalEmpresa + ", " + datosEmpresa.PoblacionEmpresa)
                    .SetFont(font)
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.RIGHT))
                    .SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(cellEncabezadoDomicilio);

                Cell cellEncabezadoRFC = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa)
                    .SetFont(font)
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.RIGHT))
                    .SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(cellEncabezadoRFC);




                Cell celdaSOLICITUD = new Cell()

                    .Add(new Paragraph("SOLICITUD NO " + solicitud.IDSolicitud + "                       Fecha Solicitud: " + solicitud.Fecha.ToShortDateString()).SetBold()
                        .SetFont(font)
                        .SetFontSize(8)
                        .SetBorder(Border.NO_BORDER)
                        .SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(celdaSOLICITUD);


                document.Add(tablaEncabezado);

                Table tablaDatos = new Table(UnitValue.CreatePercentArray(new float[] { 3, 1 }))
                .UseAllAvailableWidth().SetPadding(0).SetMargin(0)
                .SetBorder(Border.NO_BORDER);


                Cell celdaDatos = new Cell()



                    .Add(new Paragraph("\n"))
                    .Add(new Paragraph()
                        .Add(new Text("Datos del propietario: \n").SetBold().SetFontSize(8))
                        .Add(new Text(solicitud.NombrePropietario + "\n").SetFontSize(8))

                        .Add(new Text(calle.Nombre + " " + solicitud.NoExt + solicitud.NoInt + "\n").SetFontSize(8))

                        .Add(new Text(colonia.NomAsentamiento + " " + "CP: " + solicitud.CP + "  TEL: " + solicitud.Telefonouno + "\n").SetFontSize(8))


                        )



                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT);

                tablaDatos.AddCell(celdaDatos).SetBorder(Border.NO_BORDER);




                Cell celdaRecibo = new Cell()
                    .SetBorder(Border.NO_BORDER)
                    .Add(new Paragraph()
                        .Add(new Text("Fecha Compromiso: ").SetBold().SetFontSize(5))
                        .Add(new Text(solicitud.FechaCompromiso.ToShortDateString() + "      ").SetFontSize(5))
                        .Add(new Tab())
                        .Add(new Tab())
                        .Add(new Tab())
                        .Add(new Tab())
                        .Add(new Tab())
                        .Add(new Tab())
                        .Add(new Text("Recibo        ____ / ____ / ____      ")
                        .SetBold()
                        .SetFontSize(8))
                        .SetFont(font)

                        .SetTextAlignment(TextAlignment.LEFT)
                        .SetBorder(Border.NO_BORDER)) // Sin borde para el párrafo
                        .Add(new Paragraph("\n").SetBorder(Border.NO_BORDER)); // Sin borde para el salto de línea


                tablaDatos.AddCell(celdaRecibo).SetBorder(Border.NO_BORDER); // Sin borde para la celda añadida


                document.Add(tablaDatos);

                Table tablacontra = new Table(UnitValue.CreatePercentArray(new float[] { 1 }))
                    .UseAllAvailableWidth().SetPadding(0).SetMargin(0)
                    .SetBorder(Border.NO_BORDER); // Sin borde para la tabla

                Cell celdaContralineas = new Cell()
                .SetBorder(Border.NO_BORDER) // Sin borde para la celda
                .Add(new Paragraph()
                    .Add(new Text(" ________________                          ________________")
                        .SetBold()
                        .SetFontSize(5))
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetBorder(Border.NO_BORDER)); // Sin borde para el párrafo


                Cell celdaContra = new Cell()
                    .SetBorder(Border.NO_BORDER) // Sin borde para la celda
                    .Add(new Paragraph()
                        .Add(new Text(" Contratación                            Área Técnica")
                            .SetBold()
                            .SetFontSize(5))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBorder(Border.NO_BORDER)); // Sin borde para el párrafo
                tablacontra.AddCell(celdaContralineas).SetBorder(Border.NO_BORDER); // Sin borde para la celda añadida
                tablacontra.AddCell(celdaContra).SetBorder(Border.NO_BORDER); // Sin borde para la celda añadida
                tablacontra.SetMarginTop(0);
                celdaDatos.SetMarginTop(0);

                tablaSolicitud.SetMarginTop(0);




                document.Add(tablacontra);
                // Márgenes más pequeños

                ////////---------------------------------------------------------------------------

                tablaEncabezado.AddCell(cellpunteado);

                tablaEncabezado.AddCell(cellEncabezado);
                tablaEncabezado.AddCell(cellEncabezadoDomicilio);

                tablaEncabezado.AddCell(cellEncabezadoRFC);


                tablaEncabezado.AddCell(celdaSOLICITUD);

                document.Add(tablaEncabezado);

                document.Add(tablaDatos);
                // Cuarta tabla original
                Table tablaContraa = new Table(UnitValue.CreatePercentArray(new float[] { 1 }))
                    .UseAllAvailableWidth().SetPadding(0).SetMargin(0)
                    .SetBorder(Border.NO_BORDER);

                // Eliminando el texto de "Área Técnica"
                Cell celdaContraa = new Cell()
                    .SetBorder(Border.NO_BORDER)
                    .Add(new Paragraph()
                        .Add(new Text("                     Contratación")
                            .SetBold()
                            .SetFontSize(5))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBorder(Border.NO_BORDER));

                tablaContraa.AddCell(celdaContraa).SetBorder(Border.NO_BORDER);
                tablaContraa.SetMarginTop(0);

                // Agregar todas las tablas al documento



                document.Add(tablaContraa);





                ////////---------------------------------------------------------------------------


                document.Close();
                byte[] pdfBytes = ms.ToArray();
                return File(pdfBytes, "application/pdf", "Solicitud No " + id + ".pdf");
            }
        }



            [HttpGet]
            public async Task<IActionResult> GenerarFactibilidadPDf(int IDSolicitud)
            {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                //Ajustar el margen inferior para que no se superoponga con el pié dde página
                document.SetMargins(30, 50, 60, 20);

                // Cargar la fuente
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    // Si el logo no se carga correctamente
                    return null;
                }

                // Cargar la imagen desde el repositorio centralizado de los datos de la empresa
                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);

                // Ajustar la imagen
                imagen.ScaleToFit(130, 90);
                imagen.SetFixedPosition(1, 20, 680);

                // Agregar la imagen al documento

                document.Add(imagen);
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);


                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;

                // Crear una tabla con una columna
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


                // CARGAR LOS DATOS DE LA SOLICITUD
                Table tablatitulo = new Table(UnitValue.CreatePointArray(new float[] { 600 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);

                tablatitulo.SetMarginTop(80f);
                var solicitud = await _repositorioSolicitud.ObtenerDetalleAsync(IDSolicitud);
                var tipousuario = await _repositoriotipousuario.ObtenerDetalleAsync(solicitud.IDTipoUsuario);
                var tipocontrtao = await _repositoriotipocontrato.ObtenerDetalleAsync(solicitud.IDTipoContrato);
                var estadopredio = await _repositorioestadoredio.ObtenerDetalleAsync(solicitud.IDEstadoPredio);
                var regimenfiscal = await _repositorioRegimenFiscal.ObtenerDetalleAsync(solicitud.IDRegimenFiscal);
                var calle = await _repositoriocalle.ObtenerDetalleAsync(solicitud.id_calle);
                var colonia = await _repositorioColonias.ObtenerDetalleAsync(solicitud.IDColonia);
                var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(solicitud.IDComunidad);
                var municipio = await _repositorioMunicipio.ObtenerDetalleAsync(solicitud.IDMunicipio);
                var pais = await _repositorioPaises.ObtenerDetalleAsync(solicitud.IDPais);
                var estado = await _repositorioEstados.ObtenerDetalleAsync(solicitud.IDEstado);

                Cell celdatitulo = new Cell().Add(new Paragraph("ESTUDIO DE FACTIBILIDAD PARA SOLICITUD NO " + solicitud.IDSolicitud)).SetBorder(Border.NO_BORDER);
                celdatitulo.SetFont(font);
                celdatitulo.SetFontSize(fontSize: 7);
                celdatitulo.SetBold();
                celdatitulo.SetTextAlignment(TextAlignment.CENTER);
                celdatitulo.SetBackgroundColor(ColordeReporte);
                celdatitulo.SetFontColor(new DeviceRgb(255, 255, 255));

                tablatitulo.AddHeaderCell(celdatitulo);
                document.Add(tablatitulo);
                Table tablaSolicitud = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablaSolicitud.SetMarginTop(20f);
                Paragraph paragraph = new Paragraph()
                    .Add(new Text("Tipo de Usuario: ").SetBold().SetFontSize(fontSize: 6))
                    .Add(new Text(tipousuario.Descripcion))
                    .Add(new Text("          "))
                    .Add(new Text("Tipo de Contrato: ").SetBold().SetFontSize(fontSize: 6))
                    .Add(new Text(tipocontrtao.Descripcion))
                    .Add(new Text("          "))
                    .Add(new Text("Estado del Predio: ").SetBold().SetFontSize(fontSize: 6))
                    .Add(new Text(estadopredio.Descripcion))
                    .Add(new Text("\n"));

                tablaSolicitud.AddCell(new Cell().Add(paragraph).SetFontSize(fontSize: 6).SetBorder(Border.NO_BORDER));
                tablaSolicitud.AddCell(new Cell().Add(
                    new Paragraph()
                    .Add(new Text("Nombre del propietario: ").SetBold())
                    .Add(new Text(solicitud.NombrePropietario))

                    .Add(new Text("          "))
                    .Add(new Text("Solicitado por: ").SetBold())
                    .Add(new Text(solicitud.solicitadopor))
                      .Add(new Text("          "))
                    .Add(new Text("Parentesco: ").SetBold())
                    .Add(new Text(solicitud.parentesco))
                    .Add(new Text("\n"))
                 )
                   .SetFont(font)
               .SetFontSize(fontSize: 6)
               .SetBorder(Border.NO_BORDER));

                document.Add(tablaSolicitud);

                Table tablacroquis = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablacroquis.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Croquis ").SetBold())

                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 5)
                    .SetHorizontalAlignment(HorizontalAlignment.LEFT)
                    .SetBorder(Border.NO_BORDER));
                document.Add(tablacroquis);

                Table tablaCentral = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablaCentral.SetWidth(UnitValue.CreatePercentValue(90));
                tablaCentral.SetHeight(150);
                tablaCentral.SetHorizontalAlignment(HorizontalAlignment.LEFT);


                Border bordeCuadroCentral = new SolidBorder(ColorConstants.BLACK, 1f);
                tablaCentral.SetBorder(bordeCuadroCentral);


                Table tablaInterna = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);

                for (int i = 0; i < 4; i++)
                {
                    Table tablaPequena = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                    tablaPequena.SetWidth(UnitValue.CreatePercentValue(100));
                    tablaPequena.SetHeight(70);

                    Border bordeTablaPequena = new SolidBorder(ColorConstants.BLACK, 1f);
                    tablaPequena.SetBorder(bordeTablaPequena);

                    tablaPequena.AddCell(new Cell().Add(new Paragraph(" "))
                                      .SetFontSize(10)
                                      .SetBold()
                                      .SetBorder(Border.NO_BORDER));

                    Cell celdaTablaPequena = new Cell().Add(tablaPequena).SetBorder(Border.NO_BORDER);
                    tablaInterna.AddCell(celdaTablaPequena);
                }

                tablaCentral.AddCell(new Cell().Add(tablaInterna).SetBorder(Border.NO_BORDER));

                Table segundaTabla = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                segundaTabla.SetWidth(UnitValue.CreatePercentValue(50));
                segundaTabla.SetHeight(UnitValue.CreatePercentValue(100));
                segundaTabla.SetHorizontalAlignment(HorizontalAlignment.LEFT);



                segundaTabla.AddCell(new Cell().Add(
                     new Paragraph()
                        .Add(new Text("factiblidad: ").SetBold())
                        .Add(new Text("  si___   no__ "))

                         )
                   .SetFont(font)
                   .SetFontSize(fontSize: 6)
                   .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                  new Paragraph()
                      .Add(new Text("USO DE PREDIO: ").SetBold())
                  )
                  .SetFont(font)
                  .SetFontSize(fontSize: 6)
                  .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                   new Paragraph("solicitado  verificado")
                   
               )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));


                segundaTabla.AddCell(new Cell().Add(
                   new Paragraph()
                   .Add(new Text("DOMESTICO ").SetBold())
                   .Add(new Text("   Domestico"))
                   .Add(new Text("   comercial"))
                   .Add(new Text("   industrial"))
                   .Add(new Text("   publica "))



               )
               .SetFont(font)
               .SetFontSize(fontSize: 6)
               .SetBorder(Border.NO_BORDER));




                Table nuevaTabla = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                nuevaTabla.SetWidth(UnitValue.CreatePercentValue(50));
                nuevaTabla.SetHeight(UnitValue.CreatePercentValue(100));
                nuevaTabla.SetHorizontalAlignment(HorizontalAlignment.LEFT);



                nuevaTabla.AddCell(new Cell().Add(
                     new Paragraph()
                        .Add(new Text("Estado de la toma: ").SetBold())

                         )
                   .SetFont(font)
                   .SetFontSize(fontSize: 6)
                   .SetBorder(Border.NO_BORDER));

                nuevaTabla.AddCell(new Cell().Add(
                   new Paragraph("nueva")
                  
               )
                    .SetFont(font)
                    .SetFontSize(fontSize: 6)
                    .SetBorder(Border.NO_BORDER));

                nuevaTabla.AddCell(new Cell().Add(
                  new Paragraph("preparada")

              )
              .SetFont(font)
              .SetFontSize(fontSize: 6)
              .SetBorder(Border.NO_BORDER));

                nuevaTabla.AddCell(new Cell().Add(
                   new Paragraph("instalada")
               )
               .SetFont(font)
               .SetFontSize(fontSize: 6)
               .SetBorder(Border.NO_BORDER));













                Table tablaTexto = new Table(UnitValue.CreatePercentArray(new float[] { 1 }))
                 .UseAllAvailableWidth().SetPadding(0).SetMargin(0)
                 .SetBorder(Border.NO_BORDER); // Sin borde para la tabla

                Cell celdatexto = new Cell()
                    .SetBorder(Border.NO_BORDER) // Sin borde para la celda
                    .Add(new Paragraph()
                        .Add(new Text("Al subscribir la presente solicitud, me obligo a cubrir el importe de los materiales y los gastos inherentes para la instalación, así como los correspondientes a Derecho de Conexión. A la vez me obligo a liquidar oportunamente la Cuota que se me asigne conforme a la inspección realizada a mi propiedad y a las tarifas en vigor, así como a la que en lo futuro se aprueben.")
                        .SetFontSize(6)) // Ajusta el tamaño de la fuente directamente aquí
                        .SetFont(font)
                        .SetBold()
                        .SetTextAlignment(TextAlignment.JUSTIFIED))
                    .SetBorder(Border.NO_BORDER); // Sin borde para el párrafo
                Cell celdafirma = new Cell()
                   .SetBorder(Border.NO_BORDER) // Sin borde para la celda
                   .Add(new Paragraph()
                   .Add(new Paragraph("\n____________________\nFirma")
                       .SetFontSize(6)) // Ajusta el tamaño de la fuente directamente aquí
                       .SetFont(font)
                       .SetBold()
                       .SetTextAlignment(TextAlignment.CENTER))
                   .SetBorder(Border.NO_BORDER); // Sin borde para el párrafo

                tablaTexto.AddCell(celdatexto);
                tablaTexto.AddCell(celdafirma);


                Table tablaPrincipal = new Table(UnitValue.CreatePercentArray(new float[] { 200, 150, 150  })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);
                tablaPrincipal.SetHorizontalAlignment(HorizontalAlignment.CENTER);

                Cell celdaTablaCentral = new Cell().Add(tablaCentral).SetBorder(Border.NO_BORDER);
                tablaPrincipal.AddCell(celdaTablaCentral);

                Cell celdaSegundaTabla = new Cell().Add(segundaTabla).SetBorder(Border.NO_BORDER);
                tablaPrincipal.AddCell(celdaSegundaTabla);

                Cell celdanuevaTabla = new Cell().Add(nuevaTabla).SetBorder(Border.NO_BORDER);
                tablaPrincipal.AddCell(celdanuevaTabla);







                document.Add(tablaPrincipal);
                document.Add(tablaTexto);
                

                Table tablaEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth().SetPadding(0).SetMargin(0);



                document.Close();
                    byte[] pdfBytes = ms.ToArray();
                    return File(pdfBytes, "application/pdf", "Factibilidad para solictud No " + IDSolicitud + ".pdf");
                }

          
            }

        

        private async Task ImprimeListado( List<Solicitud> SolicitudList)
        {


            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                //Ajustar el margen inferior para que no se superoponga con el pié dde página
                document.SetMargins(50, 50, 70, 50);

                // Cargar la fuente
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    // Si el logo no se carga correctamente
                    return;
                }

                // Cargar la imagen desde el repositorio centralizado de los datos de la empresa
                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);

                // Ajustar la imagen
                imagen.ScaleToFit(140, 100);
                imagen.SetFixedPosition(1, 20, 680);

                // Agregar la imagen al documento
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                document.Add(imagen);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);

                // Definir el tamaño de la fuente
               
                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;
                float fontSize6 = 6;
                float fontSize7 = 7;

                // Crear una tabla con una columna

                Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();

                // Agregar los encabezados de está tabla en particular
                Cell cell = new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
                tableTitulo.AddHeaderCell(cell);


                Cell cell2 = new Cell().Add(new Paragraph("Listado de Solicitudes").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
                tableTitulo.AddHeaderCell(cell2);

                String fechaActual = DateTime.Now.ToLongDateString();

                Cell cell3 = new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize6).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER); // Centrando el texto
                cell3.SetHorizontalAlignment(HorizontalAlignment.LEFT);
                tableTitulo.AddHeaderCell(cell3);


                // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
                Div divTit = new Div().Add(tableTitulo);
                divTit.SetFixedPosition(20, 640, 600); // X, Y, Width (ajustar según sea necesario)

                document.Add(divTit);


                // Definir el tamaño de la fuente


                // Espacio para evitar superposición
                document.Add(new Paragraph("\n").SetFontSize(12));
                document.Add(new Paragraph("\n").SetFontSize(12));
                document.Add(new Paragraph("\n").SetFontSize(12));
                document.Add(new Paragraph("\n").SetFontSize(12));
                document.Add(new Paragraph("\n").SetFontSize(12));
                document.Add(new Paragraph("\n").SetFontSize(12));


                // Crear una tabla con tres columnas
                // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
                Table table = new Table(UnitValue.CreatePointArray(new float[] { 40, 60, 150, 150, 70, 70, 70 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                .UseAllAvailableWidth();

                // Encabezados
                Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                            .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



                // Agregar los encabezados de está tabla en particular
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NO")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("FECHA")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NOMBRE PROPIETARIO")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("DIRECCION")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("COLONIA")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("COMUNIDAD")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("STATUS")));




                // Añadir las filas con los datos de la lista
                foreach (var solicitud in SolicitudList)
                {
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.IDSolicitud.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.Fecha.ToShortDateString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.NombrePropietario.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    var calle = await _repositoriocalle.ObtenerDetalleAsync(solicitud.id_calle);

                    var colonia = await _repositorioColonias.ObtenerDetalleAsync(solicitud.IDColonia);
                    var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(solicitud.IDComunidad);



                    table.AddCell(new Cell().Add(new Paragraph($"{calle.Nombre} / {solicitud.NoExt} / {solicitud.NoInt}").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

                    table.AddCell(new Cell().Add(new Paragraph(colonia.NomAsentamiento.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    


                    table.AddCell(new Cell().Add(new Paragraph(comunidad.comunidad).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(solicitud.Status.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

                    table.StartNewRow();
                }

                document.Add(table);

            }

        }

    }
}
