using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;

using AQUA_CORE.Models;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using iText.Layout.Properties;
using iText.Layout.Borders;
using iText.Kernel.Colors;
using AQUA_CORE.Servicios.Servicios_PDF_Itext7;
using iText.Kernel.Events;
using iText.Kernel.Geom;
using AQUA_CORE.Controllers;
using AQUA_CORE.Models.Clientes;

using AQUA_CORE.Models.Compras;
using Microsoft.AspNetCore.Components;
using OfficeOpenXml;
using SIAAPI.Reportes;
using AQUA_CORE.Servicios.solicitudes;
using AQUA_CORE.ViewsModels;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Servicios
{
    public class PdfServicioCatalogos : IPdfServicioCatalogo
    {
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IRepositorioEstados repositorioEstados;
        private readonly IRepositorioCalle repositorioCalle;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioRegimenFiscal _repositorioRegimenFiscal;
        private readonly IRepositorioColonias _repositorioColonia;
        private readonly IRepositorioComunidades _repositorioComunidad;
        private readonly IRepositorioMetodoPago _repositorioMetodoPago;
        private readonly IRepositorioFormaPago _repositorioFormaPago;
        private readonly IRepositorioCondicionesPago _repositorioCondicionesPago;
        private readonly IRepositorioTipoIvas _repositorioTipoIva;
        private readonly IRepositorioPaises _repositorioPaises;
        private readonly IRepositorioMoneda _repositorioMoneda;
        private readonly IRepositorioUsuario _repositoriousuario;
        private readonly IRepositorioUsoCFDI _repositorioUsoCFDI;
        private readonly IRepositorioSolicitudUsuario _repositorioSolicitudUsuario;
        private readonly IRepositorioTipoUsuario _repositoriotipousuario;
        private readonly IRepositorioAlcantarillado _repositorioAlcantarillado;
        private readonly IRepositorioTarifa _repositoriotarifa;


        private DeviceRgb ColordeReporte;

        public PdfServicioCatalogos(IRespositorioDatosEmpresa repositorioEmpresa, IRepositorioEstados repositorioEstados, IRepositorioCalle repositorioCalle, IRepositorioRegimenFiscal repositorioRegimenFiscal, IRepositorioMetodoPago repositorioMetodoPago,
            IRepositorioFormaPago repositorioFormaPago, IRepositorioCondicionesPago repositorioCondicionesPago, IRepositorioTipoIvas repositorioTipoIva,
            IRepositorioPaises repositorioPaises, IRepositorioMoneda repositorioMoneda, IRepositorioUsuario repositorioUsuario, IRepositorioUsoCFDI repositorioUsoCFDI, 
            IRepositorioSolicitudUsuario repositorioSolicitudUsuario, IRepositorioTipoUsuario repositoriotipousuario, IRepositorioColonias repocol, IRepositorioComunidades repocomu,
            IRepositorioTarifa repossitoriotarifa,     IRepositorioAlcantarillado repositorioAlcantarillado)
        {


            this._datosEmpresaService = repositorioEmpresa;
            this.repositorioEstados = repositorioEstados;
            this.repositorioCalle = repositorioCalle;
            _repositorioRegimenFiscal = repositorioRegimenFiscal;
            _repositoriotarifa = repossitoriotarifa;
            _repositorioMetodoPago = repositorioMetodoPago;
            _repositorioFormaPago = repositorioFormaPago;
            _repositorioCondicionesPago = repositorioCondicionesPago;
            _repositorioTipoIva = repositorioTipoIva;
            _repositorioPaises = repositorioPaises;
            _repositorioMoneda = repositorioMoneda;
            _repositoriousuario = repositorioUsuario;
            _repositorioUsoCFDI = repositorioUsoCFDI;
            _repositoriotipousuario = repositoriotipousuario;
            _repositorioSolicitudUsuario = repositorioSolicitudUsuario;
            _repositorioColonia = repocol;
            _repositorioComunidad = repocomu;
            _repositorioAlcantarillado = repositorioAlcantarillado;
    }


        public async Task<byte[]> CreatePdfAsyncItext7<T>(List<T> data)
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

                // Agregar tabla que añade el logo al documento
                await AgregarLogoAsync(document);

                // Aquí se agrega la tabla del encabezado que todos los catálogos van a compartir
                await AddEncabezadoEmpresaContent(document);

                // Agregar métodos para agregar las tablas de cada catálogo según la lista genérica que recibe el método CreatePdfAsync

                switch (typeof(T).Name)
                {
                    case nameof(Algoritmos):
                        AddTituloContent(document, "Listado de algoritmos");
                        AddAlgoritmosContent(document, data.Cast<Algoritmos>().ToList());
                        break;

                    case nameof(CEstado):
                        AddTituloContent(document, "Listado de Estados");
                        AddEstadoContent(document, data.Cast<CEstado>().ToList());
                        break;

                    case nameof(vista_municipio):
                        AddTituloContent(document, "Listado de Municipio");
                        AddMunicipioContent(document, data.Cast<vista_municipio>().ToList());
                        break;

                    case nameof(VComunidades):
                        AddTituloContent(document, "Listado de Comunidades");
                        AddComunidadContent(document, data.Cast<VComunidades>().ToList());
                        break;

                    case nameof(CColonias):
                        AddTituloContent(document, "Listado de Colonias");
                        AddColoniaContent(document, data.Cast<CColonias>().ToList());
                        break;

                    case nameof(CCalle):
                        AddTituloContent(document, "Listado de Calle");
                        AddCalleContent(document, data.Cast<CCalle>().ToList());
                        break;

                    case nameof(Regiones):
                        AddTituloContent(document, "Listado de Región");
                        AddRegionContent(document, data.Cast<Regiones>().ToList());
                        break;

                    case nameof(vrutas):
                        AddTituloContent(document, "Listado de Rutas");
                        AddRutasContent(document, data.Cast<vrutas>().ToList());
                        break;

                    case nameof(CBrigadum):
                        AddTituloContent(document, "Listado de Brigadas");
                        AddBrigadaContent(document, data.Cast<CBrigadum>().ToList());
                        break;

                    case nameof(CLecturista):
                        AddTituloContent(document, "Listado de Lecturistas");
                        AddLecturistaContent(document, data.Cast<CLecturista>().ToList());
                        break;

                    case nameof(VsituacionAlgoritmo):
                        AddTituloContent(document, "Listado de Situaciones");
                        AddSituacionContent(document, data.Cast<VsituacionAlgoritmo>().ToList());
                        break;

                    case nameof(CMarcasmedidor):
                        AddTituloContent(document, "Listado de Marcas Medidor");
                        AddMarcasmedidorContent(document, data.Cast<CMarcasmedidor>().ToList());
                        break;

                    case nameof(CDiametro):
                        AddTituloContent(document, "Listado de Diametro de tomas");
                        AddDiametroContent(document, data.Cast<CDiametro>().ToList());
                        break;

                    case nameof(CUbicacionMedidor):
                        AddTituloContent(document, "Listado de Ubicación de Medidor");
                        AddUbicacionContent(document, data.Cast<CUbicacionMedidor>().ToList());
                        break;

                    case nameof(CTipocontrato):
                        AddTituloContent(document, "Listado de Tipo Contrato");
                        AddTipoContratoContent(document, data.Cast<CTipocontrato>().ToList());
                        break;

                    case nameof(CEstadopredio):
                        AddTituloContent(document, "Listado de Estado Predio");
                        AddEstadopredioContent(document, data.Cast<CEstadopredio>().ToList());
                        break;

                    case nameof(EstadosToma):
                        AddTituloContent(document, "Listado de Estado Toma");
                        AddEstadoTomaContent(document, data.Cast<EstadosToma>().ToList());
                        break;

                    case nameof(CGiro):
                        AddTituloContent(document, "Listado de Giro");
                        AddGiroContent(document, data.Cast<VCGiro>().ToList());
                        break;

                    case nameof(CTipoUsuario):
                        AddTituloContent(document, "Listado de Tipo Usuario");
                        AddTipoUsuarioContent(document, data.Cast<CTipoUsuario>().ToList());
                        break;


                    case nameof(CRoles):
                        AddTituloContent(document, "Listado de Tipo Roles");
                        AddTipoRolesContent(document, data.Cast<CRoles>().ToList());
                        break;

                    case nameof(COficinas):
                        AddTituloContent(document, "Listado de Oficina");
                        AddOficinaContent(document, data.Cast<COficinas>().ToList());
                        break;

                    case nameof(CFuente):
                        AddTituloContent(document, "Listado de Fuente");
                        AddFuenteContent(document, data.Cast<CFuente>().ToList());
                        break;

                    case nameof(vista_departamentos):
                        AddTituloContent(document, "Listado de Departamentos");
                        AddDepartamentoContent(document, data.Cast<vista_departamentos>().ToList());
                        break;

                    case nameof(CTipoConcepto):
                        AddTituloContent(document, "Listado de Tipo Concepto");
                        AddConceptoContent(document, data.Cast<CTipoConcepto>().ToList());
                        break;

                    case nameof(CRubros):
                        AddTituloContent(document, "Listado de Rubros");
                        AddRubrosContent(document, data.Cast<CRubros>().ToList());
                        break;

                    case nameof(vista_conceptos):
                        AddTituloContent(document, "Listado de Conceptos");
                        AddConceptosContent(document, data.Cast<vista_conceptos>().ToList());
                        break;

                    case nameof(CTipoiva):
                        AddTituloContent(document, "Listado de Tipo IVA");
                        AddTipoIVAContent(document, data.Cast<CTipoiva>().ToList());
                        break;

                    case nameof(CUsocfdi):
                        AddTituloContent(document, "Listado de Uso CFDI");
                        AddUsoCFDIContent(document, data.Cast<CUsocfdi>().ToList());
                        break;

                    case nameof(CFormapago):
                        AddTituloContent(document, "Listado de Forma Pago");
                        AddUsoFormaPagoContent(document, data.Cast<CFormapago>().ToList());
                        break;

                    case nameof(CMetodopago):
                        AddTituloContent(document, "Listado de Metodo Pago");
                        AddMetodoPagoContent(document, data.Cast<CMetodopago>().ToList());
                        break;

                    case nameof(CCondicionesPago):
                        AddTituloContent(document, "Listado de Condiciones Pago");
                        AddCondicionesPagoContent(document, data.Cast<CCondicionesPago>().ToList());
                        break;

                    case nameof(CRegimenfiscal):
                        AddTituloContent(document, "Listado de Regimen Fiscal");
                        AddRegimenFiscalContent(document, data.Cast<CRegimenfiscal>().ToList());
                        break;

                    case nameof(CClaveproductoservicio):
                        AddTituloContent(document, "Listado de Clave Producto Servicio");
                        AddProductoServicioContent(document, data.Cast<CClaveproductoservicio>().ToList());
                        break;

                    case nameof(CClaveunidad):
                        AddTituloContent(document, "Listado de Clave Unidad");
                        AddUnidadContent(document, data.Cast<CClaveunidad>().ToList());
                        break;

                    case nameof(VTarifa):
                        AddTituloContent(document, "Listado de Tarifas");
                        AddTarifaContent(document, data.Cast<VTarifa>().ToList());
                        break;


                    case nameof(PartidasPresupuestales):
                        AddTituloContent(document, "Listado de Partidas Presupuestales");
                        AddPartidasPresupuestalesContent(document, data.Cast<PartidasPresupuestales>().ToList());
                        break;

                    case nameof(CMonedum):
                        AddTituloContent(document, "Listado de Monedas");
                        AddMonedasContent(document, data.Cast<CMonedum>().ToList());
                        break;

                    case nameof(CPaise):
                        AddTituloContent(document, "Listado de Paises");
                        AddPaisesContent(document, data.Cast<CPaise>().ToList());
                        break;

                    case nameof(Cliente):
                        AddTituloContent(document, "Listado de Clientes");
                        await AddClientesContent(document, data.Cast<Cliente>().ToList());
                        break;


                    case nameof(CCuotaFija):

                        CCuotaFija valores= data.Cast<CCuotaFija>().ToList().FirstOrDefault();
                        int idtarifa = valores.tarifaId;

                        string servicio = valores.tipo_servicio;
                        CTarifa tarifa= await _repositoriotarifa.ObtenerDetalleAsync(idtarifa);

                        AddTituloContent(document, "Cuotas de " +servicio+ " de " + tarifa.Descripcion);
                        await AddCuotafijaContent(document, data.Cast<CCuotaFija>().ToList());
                        break;


                    case nameof(Porcentajes):

                        Porcentajes valores2 = data.Cast<Porcentajes>().ToList().FirstOrDefault();
                        int idtarifa3 = valores2.tarifa_id;

                        string servicio2 = valores2.tipo_servicio;
                        CTarifa tarifa4 = await _repositoriotarifa.ObtenerDetalleAsync(idtarifa3);

                        AddTituloContent(document, "Cuotas de "+servicio2+" de la tarifa " + tarifa4.Descripcion);
                        await AddCuotaporcentajesContent(document, data.Cast<Porcentajes>().ToList());
                        break;

                    case nameof(CCuotasmedidas):

                        int idtarifam = data.Cast<CCuotasmedidas>().ToList().FirstOrDefault().tarifa_id;
                        CTarifa tarifam = await _repositoriotarifa.ObtenerDetalleAsync(idtarifam);

                        AddTituloContent(document, "Cuotas de tarifa " + tarifam.Descripcion);
                        await AddCuotamedidaContent(document, data.Cast<CCuotasmedidas>().ToList());
                        break;

                        




                    default:
                        throw new ArgumentException("Tipo de datos no soportado");
                }


                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));

                document.Close();
                return ms.ToArray();
            }
        }

        private async Task AgregarLogoAsync(Document document)
        {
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
            int r=color.Red;
            int g= color.Green;
            int b= color.Blue;
            ColordeReporte = new DeviceRgb(r,g,b);
        }

        //private async Task AddEncabezadoEmpresaContent(Document document)
        //{

        //    var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

        //    ColordeReporte = new ClsColoresReporte(datosEmpresa.ColorReporte).color;
        //    // Definir el tamaño de la fuente
        //    PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        //    float fontSize12 = 12;
        //    float fontSize10 = 10;
        //    float fontSize8 = 8;

        //    // Crear una tabla con una columna

        //    Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

        //    // Agregar los encabezados de está tabla en particular
        //    Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
        //    tableEncabezado.AddHeaderCell(cell);


        //    Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa},{datosEmpresa.ColoniaEmpresa},{datosEmpresa.CodPostalEmpresa},{datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
        //    tableEncabezado.AddHeaderCell(cell2);


        //    Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
        //    tableEncabezado.AddHeaderCell(cell3);




        //    // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
        //    Div divEnc = new Div().Add(tableEncabezado);
        //    divEnc.SetFixedPosition(160, 680, 450); // X, Y, Width (ajustar según sea necesario)

        //    document.Add(divEnc);

        //}
        private async Task AddEncabezadoEmpresaContent(Document document)
        {
            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

            // Verifica que ColorReporte no sea NULL antes de crear la instancia de ClsColoresReporte
            

            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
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
        }


        private void AddTituloContent(Document document, string tituloReporte)
        {


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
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


            Cell cell2 = new Cell().Add(new Paragraph(tituloReporte).SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableTitulo.AddHeaderCell(cell2);

            String fechaActual = DateTime.Now.ToLongDateString();

            Cell cell3 = new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize6).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER); // Centrando el texto
            cell3.SetHorizontalAlignment( HorizontalAlignment.LEFT);
            tableTitulo.AddHeaderCell(cell3);


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div divTit = new Div().Add(tableTitulo);
            divTit.SetFixedPosition(20, 640, 600); // X, Y, Width (ajustar según sea necesario)

            document.Add(divTit);

        }

        private void AddAlgoritmosContent(Document document, List<Algoritmos> algoritmosList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePointArray(new float[] { 300, 200, 100})).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Acción").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Meses").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var algoritmo in algoritmosList)
            {
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.Descrip).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.Accion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.nodemeses.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }



            document.Add(table);

        }


        private void AddEstadoContent(Document document, List<CEstado> estadoList)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize8 = 8;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Table
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("CÓDIGO DEL ESTADO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("ESTADO")));


            foreach (var estado in estadoList)
            {


                table.AddCell(new Cell().SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(font).SetFontSize(fontSize8).SetBorder(Border.NO_BORDER)
                    .Add(new Paragraph(estado.c_estado.ToString())));

                table.AddCell(new Cell().SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(font).SetFontSize(fontSize8).SetBorder(Border.NO_BORDER)
                    .Add(new Paragraph(estado.Estado)));


            }

            document.Add(table);
        }





        private void AddMunicipioContent(Document document, List<vista_municipio> municipioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Añadir las filas con los datos de la lista
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("CLAVE MUNICIPIO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("ESTADO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("DESCRIPCIÓN")));

            foreach (var municipio in municipioList)
            {
                table.AddCell(new Cell().SetTextAlignment(TextAlignment.CENTER)
                   .SetFont(font).SetFontSize(fontSize7).SetBorder(Border.NO_BORDER)
                   .Add(new Paragraph(municipio.C_Municipio.ToString())));

                table.AddCell(new Cell().SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(font).SetFontSize(fontSize7).SetBorder(Border.NO_BORDER)
                    .Add(new Paragraph(municipio.Estado)));

                table.AddCell(new Cell().SetTextAlignment(TextAlignment.CENTER)
                  .SetFont(font).SetFontSize(fontSize7).SetBorder(Border.NO_BORDER)
                  .Add(new Paragraph(municipio.Descripcion)));

            }
            document.Add(table);


        }





        private void AddComunidadContent(Document document, List<VComunidades> comunidadList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("COMUNIDAD").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MUNICIPIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            //table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var comunidad in comunidadList)
            {
                table.AddCell(new Cell().Add(new Paragraph(comunidad.Comunidad).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(comunidad.Municipio).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }

            document.Add(table);

        }



        private void AddColoniaContent(Document document, List<CColonias> coloniaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular

            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE COLONIA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE CODIGO POSTAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE ").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in coloniaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.C_Colonia).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.C_CodigoPostal).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.NomAsentamiento).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }


            document.Add(table);

        }




        private void AddCalleContent(Document document, List<CCalle> calleList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NUMERO USUARIOS").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            //table.AddHeaderCell(new Cell().Add(new Paragraph("NomAsentamiento").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in calleList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.Nombre).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.n_usuarios.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                //table.AddCell(new Cell().Add(new Paragraph(colonia.NomAsentamiento).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            document.Add(table);

        }




        private void AddRegionContent(Document document, List<Regiones> regionList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE REGION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("REGION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in regionList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.clave_region).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Region.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }



            document.Add(table);

        }




        private void AddRutasContent(Document document, List<vrutas> rutaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 2, 2, 2, 2, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("RUTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("REGION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TOMA LECTURA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CAPTURA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CALCULO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("APLICACION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CIERRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in rutaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.Ruta).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.REGION.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.TomaLec.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Captura.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Calculo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Aplicacion.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Cierre.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);

        }




        private void AddBrigadaContent(Document document, List<CBrigadum> brigadaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TELEFONO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var brigada in brigadaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(brigada.NOMBRE).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(brigada.TELEFONO.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }



            document.Add(table);

        }




        private void AddLecturistaContent(Document document, List<CLecturista> lecturistaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TELEFONO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var lecturista in lecturistaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(lecturista.NOMBRE).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(lecturista.TELEFONO.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }



        private void AddSituacionContent(Document document, List<VsituacionAlgoritmo> situacionList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 1 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("SITUACION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("ALGORITMO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TIPO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var situacion in situacionList)
            {
                table.AddCell(new Cell().Add(new Paragraph(situacion.Letra +" " +situacion.Situacion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(situacion.Algoritmo).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(situacion.Tipo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }



        private void AddMarcasmedidorContent(Document document, List<CMarcasmedidor> marcasList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DIGITOS").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var marcas in marcasList)
            {
                table.AddCell(new Cell().Add(new Paragraph(marcas.descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(marcas.Digitos.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }
            document.Add(table);



        }




        private void AddDiametroContent(Document document, List<CDiametro> diametroList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var diametro in diametroList)
            {
                table.AddCell(new Cell().Add(new Paragraph(diametro.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);

        }




        private void AddUbicacionContent(Document document, List<CUbicacionMedidor> ubicacionList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var ubi in ubicacionList)
            {
                table.AddCell(new Cell().Add(new Paragraph(ubi.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);

        }




        private void AddTipoContratoContent(Document document, List<CTipocontrato> contratoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE TIPO CONTRATO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var contrato in contratoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(contrato.ClaveTipoContrato).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(contrato.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }




        private void AddEstadopredioContent(Document document, List<CEstadopredio> predioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var predio in predioList)
            {
                table.AddCell(new Cell().Add(new Paragraph(predio.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);

        }




        private void AddEstadoTomaContent(Document document, List<EstadosToma> estadotomaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FONDO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MOSTRAR").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var toma in estadotomaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(toma.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(toma.C_Fondo).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(toma.Mostrar.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);
        }




        private void AddGiroContent(Document document, List<VCGiro> giroList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CODIGO GIRO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NUMERO USUARIOS").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PROMEDIO ANUAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var giro in giroList)
            {
                table.AddCell(new Cell().Add(new Paragraph(giro.codgir).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(giro.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(giro.N_Usuarios.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));


            }


            document.Add(table);

        }




        private void AddTipoUsuarioContent(Document document, List<CTipoUsuario> tipousuarioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
        
            // Añadir las filas con los datos de la lista
            foreach (var usuario in tipousuarioList)
            {
                table.AddCell(new Cell().Add(new Paragraph(usuario.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }



            document.Add(table);

        }




        private void AddTipoRolesContent(Document document, List<CRoles> rolesList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var rol in rolesList)
            {
                table.AddCell(new Cell().Add(new Paragraph(rol.nombre).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(rol.descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }




        private void AddOficinaContent(Document document, List<COficinas> oficinaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("OFICINA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var oficina in oficinaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(oficina.Oficina).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }



        private void AddFuenteContent(Document document, List<CFuente> fuenteList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var fuente in fuenteList)
            {
                table.AddCell(new Cell().Add(new Paragraph(fuente.NOMBRE).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }




        private void AddDepartamentoContent(Document document, List<vista_departamentos> departamentoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 2, 2, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE DEPARTAMENTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("RESPONSABLE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE DEPARTAMENTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("ACTIVO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE ROL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var departamentos in departamentoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Nombre_Departamento).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Responsable).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Clave_Departamento).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Activo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Nombre_Rol).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);

        }




        private void AddConceptoContent(Document document, List<CTipoConcepto> tipoconceptoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID TIPO CONCEPTO ").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
         
            // Añadir las filas con los datos de la lista
            foreach (var concepto in tipoconceptoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(concepto.idc_tipoconcepto.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.descripicion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }
            document.Add(table);

        }





        private void AddRubrosContent(Document document, List<CRubros> rubroList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("SISTEMA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var rubros in rubroList)
            {
                table.AddCell(new Cell().Add(new Paragraph(rubros.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(rubros.Sistema.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }




        private void AddConceptosContent(Document document, List<vista_conceptos> conceptosList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 3, 3, 4, 4, 2, 3, 3, 3, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MONTO INICIAL").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION RUBRO").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION CONCEPTO").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("APLICA IVA").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CUENTA CONTABLE").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("UNIDAD SAT").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE SAT").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PORCENTAJE").SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var concepto in conceptosList)
            {
                table.AddCell(new Cell().Add(new Paragraph(concepto.Descripcion_concepto).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.Monto_Inicial.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.Descripcion_rubro).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.descripicion_TC).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.AplicaIVA.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.cta_cont).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.unidadsat).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.clavesat).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.porcentaje.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }



        private void AddTipoIVAContent(Document document, List<CTipoiva> tipoIVAList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("TASA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION TIPO IVA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var tipoiva in tipoIVAList)
            {
                table.AddCell(new Cell().Add(new Paragraph(tipoiva.Tasa.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(tipoiva.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }
            document.Add(table);

        }




        private void AddUsoCFDIContent(Document document, List<CUsocfdi> CFDIList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE CFDI").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION USO CFDI").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var CFDI in CFDIList)
            {
                table.AddCell(new Cell().Add(new Paragraph(CFDI.ClaveCFDI.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(CFDI.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }




        private void AddUsoFormaPagoContent(Document document, List<CFormapago> formapagoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE FORMA PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var formapago in formapagoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(formapago.ClaveFormaPago.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(formapago.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }




        private void AddMetodoPagoContent(Document document, List<CMetodopago> metodopagoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE METODO PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION METODO PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var metodopago in metodopagoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(metodopago.ClaveMetodoPago.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(metodopago.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);

        }




        private void AddCondicionesPagoContent(Document document, List<CCondicionesPago> conpagoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE CONDICIONES PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION CONDICIONES PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DIAS CREDITO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var conpago in conpagoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(conpago.ClaveCondicionesPago.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(conpago.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(conpago.Dias_Credito.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);
        }




        private void AddRegimenFiscalContent(Document document, List<CRegimenfiscal> RegimenList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 3, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE REGIMEN FISCAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION ").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("APLICA FISICA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("APLICA MORAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var regimen in RegimenList)
            {
                table.AddCell(new Cell().Add(new Paragraph(regimen.ClaveRegimenFiscal.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(regimen.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(regimen.AplicaFisica.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(regimen.AplicaMoral.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }



        private void AddProductoServicioContent(Document document, List<CClaveproductoservicio> servicioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE PRODUCTO SERVICIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCION ").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
   
            // Añadir las filas con los datos de la lista
            foreach (var producto in servicioList)
            {
                table.AddCell(new Cell().Add(new Paragraph(producto.ClaveProdServ.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(producto.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);
        }




        private void AddUnidadContent(Document document, List<CClaveunidad> unidadList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE UNIDAD").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TIPO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var unidad in unidadList)
            {
                table.AddCell(new Cell().Add(new Paragraph(unidad.ClaveUnidad.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.Nombre).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.Tipo).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }
            document.Add(table);
        }





        private void AddTarifaContent(Document document, List<VTarifa> VTarifaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 4, 3, 3, 2, 2, 2, 2, 2, 2 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("ID")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("DESCRIPCION TARIFA")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("TIPO TARIFA")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("TIPO USUARIO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("MODO ALCANTARILLADO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("MODO SANEAMIENTO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("MODO SANEAMIENTO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("COBRA SANEAMIENTO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("COBRA RECARGO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("CON MEMORIA")));

            // Añadir las filas con los datos de la lista
            foreach (var Tarifa in VTarifaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.TarifaId.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.DescripcionTarifa).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.TipoTarifa.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.TipoUsuario).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
               
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.ModoCobroAlcantarillado.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.ModoCobroSaneamiento.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.IVAAlConsumo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.IVAAlcantarillado.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.IVAASaneamiento.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.ConMemoria.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }


        private void AddPartidasPresupuestalesContent(Document document, List<PartidasPresupuestales> PartidasPresupuestalesList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CLAVE PARTIDA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCIÓN").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MONTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PERIODO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var unidad in PartidasPresupuestalesList)
            {
                table.AddCell(new Cell().Add(new Paragraph(unidad.ClavePartida.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.Descripcion).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.Monto.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.Periodo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }
            document.Add(table);
        }





        private void AddMonedasContent(Document document, List<CMonedum> MonedasList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 3, 2, 2 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("CLAVE MONEDA")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("DESCRIPCION")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NUMERO DECIMAL")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("VARIACION")));


            // Añadir las filas con los datos de la lista
            foreach (var Tarifa in MonedasList)
            {
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.ClaveMoneda).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.Descripcion.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.NoDecimales.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.Variacion.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }

        private void AddPaisesContent(Document document, List<CPaise> PaisesList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 3 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("CODIGO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("PAIS")));


            // Añadir las filas con los datos de la lista
            foreach (var Tarifa in PaisesList)
            {
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.Codigo).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.Pais.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }

        private void AddMCalleContent(Document document, List<MCalle> MCalleList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Material")));
            // Añadir las filas con los datos de la lista
            foreach (var Tarifa in MCalleList)
            {
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.material).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }
            document.Add(table);

        }

        private void AddMaterialTomaContent(Document document, List<MToma> PaisesList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("MATERIAL")));


            // Añadir las filas con los datos de la lista
            foreach (var Tarifa in PaisesList)
            {
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.material).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }

        private void AddMaterialBanquetaContent(Document document, List<MBanqueta> PaisesList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("MATERIAL")));


            // Añadir las filas con los datos de la lista
            foreach (var Tarifa in PaisesList)
            {
                table.AddCell(new Cell().Add(new Paragraph(Tarifa.material).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);

        }

        private async
        Task
        AddClientesContent(Document document, List<Cliente> ClientesList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePointArray(new float[] { 120, 120, 80, 80, 80, 100, 80 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular

            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("EMPRESA")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("DIRECCION")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("RFC")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("TELEFONO UNO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("TELEFONO DOS")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("PAGO")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("STATUS")));



            // Añadir las filas con los datos de la lista
            foreach (var clientes in ClientesList)
            {
                var regimen = await _repositorioRegimenFiscal.ObtenerDetalleAsync(clientes.IDRegimenFiscal);
                var moneda = await _repositorioMoneda.ObtenerDetalleAsync(clientes.IDMoneda);
                var condicionesdepago = await _repositorioCondicionesPago.ObtenerDetalleAsync(clientes.IDCondicionesPago);
                var IVA = await _repositorioTipoIva.ObtenerDetalleAsync(clientes.IDTipoIVA);
                var pais = await _repositorioPaises.ObtenerDetalleAsync(clientes.IDPais);
                var uso = await _repositorioUsoCFDI.ObtenerDetalleAsync(clientes.IDUsoCFDI);
                var metododepago = await _repositorioMetodoPago.ObtenerDetalleAsync(clientes.IDMetodoPago);
                var formadepago = await _repositorioFormaPago.ObtenerDetalleAsync(clientes.IDFormaPago);

                table.AddCell(new Cell().Add(new Paragraph(clientes.Empresa + "\n" + "Regimen: " + regimen.ClaveRegimenFiscal.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(clientes.Calle + clientes.NoExt + " " + clientes.NoInt + "\n" + clientes.Colonia + "\n" + clientes.Municipio).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));


                table.AddCell(new Cell().Add(new Paragraph(clientes.RFC.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(clientes.Telefonouno.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(clientes.Telefonodos.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));




                table.AddCell(new Cell().Add(new Paragraph(moneda.ClaveMoneda + "\nForma:" + formadepago.ClaveFormaPago + "\nMetodo:" + metododepago.ClaveMetodoPago + "\n" + condicionesdepago.Descripcion + "\nUso:" + uso.ClaveCFDI).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

                table.AddCell(new Cell().Add(new Paragraph(clientes.Status).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }

            document.Add(table);
        }

        private async Task AddCuotafijaContent(Document document, List<CCuotaFija> cCuotaFijas)
        {
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
         

            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;

           

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePointArray(new float[] { 120, 120, 100 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth().SetPaddingTop(30);
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular

            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Tarifa ID")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Año")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Monto")));
            


            // Añadir las filas con los datos de la lista
            foreach (var cuota in cCuotaFijas)
            {
               

                table.AddCell(new Cell().Add(new Paragraph(cuota.tarifaId.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(cuota.periodo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));


                table.AddCell(new Cell().Add(new Paragraph(cuota.cuota.ToString("C")).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                
            }

            document.Add(table);
        }


        private async Task AddCuotaporcentajesContent(Document document, List<Porcentajes> cCuotaFijas)
        {
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;



            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePointArray(new float[] { 120, 120, 100 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth().SetPaddingTop(30);
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular

            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Tarifa ID")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Año")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Monto")));



            // Añadir las filas con los datos de la lista
            foreach (var cuota in cCuotaFijas)
            {


                table.AddCell(new Cell().Add(new Paragraph(cuota.tarifa_id.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(cuota.periodo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));


                table.AddCell(new Cell().Add(new Paragraph(cuota.porcentaje.ToString()+"%").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }

            document.Add(table);
        }


        private async Task AddCuotamedidaContent(Document document, List<CCuotasmedidas> cCuotamedida)
        {
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize8 = 8;
            float fontSize7 = 7;



            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePointArray(new float[] { 50, 120, 100, 100, 100 }))
                .SetMarginLeft(10)
                .SetMarginRight(10)
                        .UseAllAvailableWidth().SetPaddingTop(30);
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize8).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);



            // Agregar los encabezados de está tabla en particular

            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Tarifa ID")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Año")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Rango Inf")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Rango Sup")));
            table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Monto")));

            // Añadir las filas con los datos de la lista
            foreach (var cuota in cCuotamedida)
            {


                table.AddCell(new Cell().Add(new Paragraph(cuota.tarifa_id.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(cuota.periodo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));


                table.AddCell(new Cell().Add(new Paragraph(cuota.rango_inferior.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(cuota.rango_superior.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(cuota.monto.ToString("C")).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }
            

            document.Add(table);
        }




    }


}
