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

        [HttpGet]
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
            IEnumerable<Solicitud> enumerableAlgoritmos = await _repositorioSolicitud.ObtenerListado();
            List<Solicitud> listadoAlgoritmos = enumerableAlgoritmos.ToList();

            // Generar el reporte PDF
            byte[] pdfBytes = await _pdfService.CreatePdfAsyncItext7(listadoAlgoritmos);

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
                document.SetMargins(50, 50, 70, 50);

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
                imagen.ScaleToFit(140, 100);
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
                Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                // Agregar los encabezados de esta tabla en particular
                Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell);

                Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell2);

                Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell3);

                // Se crea un contenedor al que se agrega la tabla y después se agrega el contenedor al documento
                Div divEnc = new Div().Add(tableEncabezado);
                divEnc.SetFixedPosition(160, 680, 450); // X, Y, Width (ajustar según sea necesario)

                document.Add(divEnc);

                // CARGAR LOS DATOS DE LA SOLICITUD
                Table tablatitulo = new Table(UnitValue.CreatePointArray(new float[] { 600 })).UseAllAvailableWidth();

                tablatitulo.SetMarginTop ( 80f);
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

                Cell celdatitulo = new Cell().Add(new Paragraph("SOLICITUD NO "+ solicitud.IDSolicitud)).SetBorder(Border.NO_BORDER);
                celdatitulo.SetFont(font);
                celdatitulo.SetFontSize(fontSize8);
                celdatitulo.SetBold();
                celdatitulo.SetTextAlignment(TextAlignment.CENTER);
                celdatitulo.SetBackgroundColor(ColordeReporte);

                tablatitulo.AddHeaderCell(celdatitulo);
                document.Add(tablatitulo);

                // Agregar las tres celdas a la tabla tablaus
               

                // Crear la tabla tablaSolicitud que estará debajo de tablaus
                Table tablaSolicitud = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
                tablaSolicitud.SetMarginTop(20f);

                // Crear un párrafo y agregar partes del texto con diferentes estilos
                Paragraph paragraph = new Paragraph()
                    .Add(new Text("Tipo de Usuario: ").SetBold()) // Negritas solo para "Tipo de Usuario:"
                    .Add(new Text(tipousuario.Descripcion)) // Texto normal para el valor concatenado de Tipo de Usuario
                    .Add(new Text("  Tipo de Contrato: ").SetBold()) // Negritas solo para "Tipo de Contrato:"
                    .Add(new Text(tipocontrtao.Descripcion)) // Texto normal para el valor concatenado de Tipo de Contrato
                    .Add(new Text("  Estado del Predio: ").SetBold()) // Negritas solo para "Estado del Predio:"
                    .Add(new Text(estadopredio.Descripcion)) // Texto normal para el valor concatenado de Estado del Predio
                    .Add(new Text("\n")); // Agregar saltos de línea al final

                // Agregar el párrafo a la tabla
                tablaSolicitud.AddCell(new Cell().Add(paragraph).SetFontSize(fontSize: 7).SetBorder(Border.NO_BORDER));

                // Agregar datos de la solicitud a la tablaSolicitud
                // Crear un párrafo y agregar partes del texto con diferentes estilos para "Nombre del propietario"
                tablaSolicitud.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Nombre del propietario: ").SetBold()) // Negritas para "Nombre del propietario:"
                        .Add(new Text(solicitud.NombrePropietario)) // Texto normal para el valor concatenado
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                // Crear un párrafo y agregar partes del texto con diferentes estilos para "Parentesco"
                tablaSolicitud.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Parentesco: ").SetBold()) // Negritas para "Parentesco:"
                        .Add(new Text(solicitud.parentesco)) // Texto normal para el valor concatenado
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                // Crear un párrafo y agregar partes del texto con diferentes estilos para "Solicitado por"
                tablaSolicitud.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Solicitado por: ").SetBold()) // Negritas para "Solicitado por:"
                        .Add(new Text(solicitud.solicitadopor)) // Texto normal para el valor concatenado
                        .Add(new Text("\n")) // Agregar salto de línea
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));


                // Agregar la tabla tablaSolicitud al documento
                document.Add(tablaSolicitud);



                //////////////////////////////////////////////////////////////////////////
                // Crear la tabla principal (contenedora) que se mostrará a la mitad de la hoja
                Table tablaCentral = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
                tablaCentral.SetWidth(UnitValue.CreatePercentValue(90)); // Ancho del 90% de la página
                tablaCentral.SetHeight(150); // Altura de 500 puntos
                tablaCentral.SetHorizontalAlignment(HorizontalAlignment.LEFT); // Alinear a la izquierda

                // Definir un borde sólido negro para la tabla central
                Border bordeCuadroCentral = new SolidBorder(ColorConstants.BLACK, 1f);
                tablaCentral.SetBorder(bordeCuadroCentral); // Aplicar borde a la tabla central

                // Crear una tabla interna con 2 columnas y 2 filas
                Table tablaInterna = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();

                // Crear cuatro tablas internas y agregarlas a la tabla 2x2
                for (int i = 0; i < 4; i++)
                {
                    // Crear una tabla individual interna
                    Table tablaPequena = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
                    tablaPequena.SetWidth(UnitValue.CreatePercentValue(100)); // Ajustar el ancho de cada tabla pequeña
                    tablaPequena.SetHeight(70); // Ajustar la altura de cada tabla pequeña

                    // Agregar un borde a la tabla pequeña
                    Border bordeTablaPequena = new SolidBorder(ColorConstants.BLACK, 1f);
                    tablaPequena.SetBorder(bordeTablaPequena);

                    // Agregar contenido de ejemplo a la tabla pequeña
                    tablaPequena.AddCell(new Cell().Add(new Paragraph(" "))
                                      .SetFontSize(10)
                                      .SetBold()
                                      .SetBorder(Border.NO_BORDER));

                    // Agregar la tabla pequeña a la tabla 2x2
                    Cell celdaTablaPequena = new Cell().Add(tablaPequena).SetBorder(Border.NO_BORDER);
                    tablaInterna.AddCell(celdaTablaPequena);
                }

            
                tablaCentral.AddCell(new Cell().Add(tablaInterna).SetBorder(Border.NO_BORDER));


                Table segundaTabla = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
                segundaTabla.SetWidth(UnitValue.CreatePercentValue(100));
                segundaTabla.SetHeight(UnitValue.CreatePercentValue(200)); 
                segundaTabla.SetHorizontalAlignment(HorizontalAlignment.LEFT);

                // Agregar las celdas con formato
                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("RFC: ").SetBold()) // Negritas para "RFC:"
                        .Add(new Text(solicitud.RFC)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Regimen fiscal: ").SetBold()) // Negritas para "Regimen fiscal:"
                        .Add(new Text(regimenfiscal.Descripcion)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Domicilio: ").SetBold()) // Negritas para "Domicilio:"
                        .Add(new Text(calle.Nombre + " " + solicitud.NoExt + " " + solicitud.NoInt)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Referencias: ").SetBold()) // Negritas para "Referencias:"
                        .Add(new Text(solicitud.Referencias)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Colonia: ").SetBold()) // Negritas para "Colonia:"
                        .Add(new Text(colonia.NomAsentamiento)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Comunidad: ").SetBold()) // Negritas para "Comunidad:"
                        .Add(new Text(comunidad.comunidad)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Municipio: ").SetBold()) // Negritas para "Municipio:"
                        .Add(new Text(municipio.Descripcion)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Código Postal: ").SetBold()) // Negritas para "Código Postal:"
                        .Add(new Text(solicitud.CP)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("País: ").SetBold()) // Negritas para "País:"
                        .Add(new Text(pais.Pais)) // Texto normal para el valor
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Estado: ").SetBold()) // Negritas para "Estado:"
                        .Add(new Text(estado.Estado)) // Texto normal para el valor
                        .Add(new Text("\n\n")) // Saltos de línea
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize: 7)
                    .SetBorder(Border.NO_BORDER));

                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph()
                        .Add(new Text("Al subscribir la presente solicitud, me obligo a cubrir el importe de los materiales y los gastos inherentes para la instalación, así como los correspondientes a Derecho de Conexión. A la vez me obligo a liquidar oportunamente la Cuota que se me asigne conforme a la inspección realizada a mi propiedad y a las tarifas en vigor, así como a la que en lo futuro se aprueben.").SetFontSize(fontSize:7))
                    )
                    .SetFont(font)
                    .SetFontSize(fontSize10)
                    .SetBorder(Border.NO_BORDER));

                // Agregar la línea de firma
                segundaTabla.AddCell(new Cell().Add(
                    new Paragraph("\n____________________\nFirma")
                    ).SetFont(font).SetFontSize(fontSize: 7).SetBold().SetBorder(Border.NO_BORDER));

                Table tablaPrincipal = new Table(UnitValue.CreatePercentArray(new float[] { 250, 350 })).UseAllAvailableWidth();
                tablaPrincipal.SetHorizontalAlignment(HorizontalAlignment.CENTER);

                Cell celdaTablaCentral = new Cell().Add(tablaCentral).SetBorder(Border.NO_BORDER);
                tablaPrincipal.AddCell(celdaTablaCentral);

                Cell celdaSegundaTabla = new Cell().Add(segundaTabla).SetBorder(Border.NO_BORDER);
                tablaPrincipal.AddCell(celdaSegundaTabla);

                document.Add(tablaPrincipal);

                ////////PEDAZOS
                // Crear la tabla principal (contenedora) que se mostrará a la mitad de la hoja
                Table tablaEncabezadoTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
                tablaEncabezadoTitulo.SetMarginTop(20f);

                // Tabla de Encabezado
                Table tablaEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
                Cell cellEncabezado = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa)
                    .SetFont(font)
                    .SetFontSize(7)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetBackgroundColor(ColordeReporte))
                    .SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(cellEncabezado);

                Cell cellEncabezadoDomicilio = new Cell().Add(new Paragraph(datosEmpresa.DomicilioEmpresa + ", " + datosEmpresa.ColoniaEmpresa + ", " + datosEmpresa.CodPostalEmpresa + ", " + datosEmpresa.PoblacionEmpresa)
                    .SetFont(font)
                    .SetFontSize(6)
                    .SetTextAlignment(TextAlignment.RIGHT))
                    .SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(cellEncabezadoDomicilio);

                Cell cellEncabezadoRFC = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa)
                    .SetFont(font)
                    .SetFontSize(6)
                    .SetTextAlignment(TextAlignment.RIGHT))
                    .SetBorder(Border.NO_BORDER);
                tablaEncabezado.AddCell(cellEncabezadoRFC);

                tablaEncabezadoTitulo.AddCell(new Cell().Add(tablaEncabezado).SetTextAlignment(TextAlignment.RIGHT).SetBorder(Border.NO_BORDER));

                // Definir la tablaDatos con una sola columna
                Table tablaDatos = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                // Crear la celda con los datos en una sola línea y aplicar tamaño de fuente 7, sin bordes
                Cell celdaDatos = new Cell()
                    .Add(new Paragraph()
                        .Add(new Text("Colonia: ").SetBold().SetFontSize(6)) // Etiqueta Colonia
                        .Add(new Text(colonia.NomAsentamiento + "     ").SetFontSize(6)) // Valor Colonia con espacio
                        .Add(new Text("Código Postal: ").SetBold().SetFontSize(6)) // Etiqueta Código Postal
                        .Add(new Text(solicitud.CP + "     ").SetFontSize(6)) // Valor Código Postal con espacio
                        .Add(new Text("Teléfono: ").SetBold().SetFontSize(6)) // Etiqueta Teléfono
                        .Add(new Text(solicitud.Telefonouno).SetFontSize(6)))
                    .Add(new Paragraph("\n")) // Salto de línea para separar la siguiente sección
                    .Add(new Paragraph("SOLICITUD NO " + solicitud.IDSolicitud + "                                                                                                                                                                                  Fecha: " + solicitud.Fecha)
                        .SetFont(font)
                        .SetFontSize(6) // Mantener este en tamaño 8
                        .SetBold()
                        .SetBorder(Border.NO_BORDER) // Asegurar que no haya bordes en la celda
                        .SetTextAlignment(TextAlignment.LEFT))
                    .Add(new Paragraph("\n")) // Otro salto de línea
                    .Add(new Paragraph()
                        .Add(new Text("Nombre del propietario: ").SetBold().SetFontSize(6)) // Nombre del propietario
                        .Add(new Text(solicitud.NombrePropietario + "      " + "       " ).SetFontSize(6)) // Valor de Nombre del propietario
                        .Add(new Text("Domicilio: ").SetBold().SetFontSize(6)) // Domicilio
                        .Add(new Text(calle.Nombre + " " + solicitud.NoExt + " " + solicitud.NoInt).SetFontSize(6)))
                    .SetBorder(Border.NO_BORDER); // Asegurar que no haya bordes en la celda
                tablaDatos.AddCell(celdaDatos);

                Table tablarecibo = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                // Crear la celda con los datos en una sola línea y aplicar tamaño de fuente 7, sin bordes
                Cell celdaRecibo = new Cell()
                    .Add(new Paragraph()
                        .Add(new Text("Recibo        ____ / ____ / ____").SetBold().SetFontSize(6))                                                                                                         
                        .SetFont(font)
                        .SetFontSize(6) // Mantener este en tamaño 8
                        .SetBold()
                        .SetBorder(Border.NO_BORDER)
                        .SetTextAlignment(TextAlignment.RIGHT))
                    .Add(new Paragraph("\n")) // Otro salto de línea
                    .Add(new Paragraph()
                    .Add(new Text("Comerzialización                                                                                          _______________               _______________").SetBold().SetFontSize(6)) // Nombre del propietario

                    .SetBorder(Border.NO_BORDER)); // Asegurar que no haya bordes en la celda
                tablarecibo.AddCell(celdaRecibo);

                Table tablacontra = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                // Crear la celda con los datos en una sola línea y aplicar tamaño de fuente 7, sin bordes
                Cell celdaContra = new Cell()
                    .Add(new Paragraph()
                    .Add(new Text("  Contratación                     Área Técnica").SetBold().SetFontSize(6)) // Nombre del propietario
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetBorder(Border.NO_BORDER)); // Asegurar que no haya bordes en la celda
                               

                tablarecibo.AddCell(celdaContra);

                document.Add(tablaEncabezadoTitulo);
                document.Add(tablaDatos);
                document.Add(tablarecibo);
                document.Add(tablacontra);






                // Después puedes continuar con tu tabla principal o cualquier otra tabla

                ////////PEDAZOS


                document.Close();
                byte[] pdfBytes = ms.ToArray();
                return File(pdfBytes, "application/pdf", "Solicitud No " + id + ".pdf");
            }
            
           
        }

    }
}
