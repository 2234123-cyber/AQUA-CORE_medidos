using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;
using System;
using System.IO;
using AQUA_CORE.Models;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using iText.Layout.Properties;
using iText.Layout.Borders;
using iText.Kernel.Colors;
using AQUA_CORE.Servicios.Servicios_PDF_Itext7;
using iText.Kernel.Events;

namespace AQUA_CORE.Servicios
{
    public class PdfServicioCatalogos : IPdfServicioCatalogo
    {
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;

        public PdfServicioCatalogos(IRespositorioDatosEmpresa repositorioEmpresa)
        {


            this._datosEmpresaService = repositorioEmpresa;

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

                    case nameof(CSituacion):
                        AddTituloContent(document, "Listado de Situaciones");
                        AddSituacionContent(document, data.Cast<CSituacion>().ToList());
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
                        AddGiroContent(document, data.Cast<CGiro>().ToList());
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
            document.Add(imagen);
        }

        private async Task AddEncabezadoEmpresaContent(Document document)
        {

            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize12 = 12;
            float fontSize10 = 10;
            float fontSize8 = 8;

            // Crear una tabla con una columna

            Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableEncabezado.AddHeaderCell(cell);


            Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa},{datosEmpresa.ColoniaEmpresa},{datosEmpresa.CodPostalEmpresa},{datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableEncabezado.AddHeaderCell(cell2);


            Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableEncabezado.AddHeaderCell(cell3);




            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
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
            float fontSize7 = 7;

            // Crear una tabla con una columna

            Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            Cell cell = new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableTitulo.AddHeaderCell(cell);


            Cell cell2 = new Cell().Add(new Paragraph(tituloReporte).SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableTitulo.AddHeaderCell(cell2);

            String fechaActual = DateTime.Now.ToLongDateString();

            Cell cell3 = new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER); // Centrando el texto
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
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2, 2})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Acción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Meses").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var algoritmo in algoritmosList)
            {
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.clave.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.Descrip).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.Accion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER)); 
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.nodemeses.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddAlgortimosContent(Document document, Algoritmos objAlgoritmo)
        {

            document.Add(new Paragraph($"Clave: {objAlgoritmo.clave}"));
            document.Add(new Paragraph($"Dirección: {objAlgoritmo.Descrip}"));

        }


        private void AddEstadoContent(Document document, List<CEstado> estadoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2, 2 })).UseAllAvailableWidth();
            table.SetAutoLayout();
            table.SetPadding(5f); // Añadir padding entre el contenido y los bordes de la celda
            table.SetMargin(10f); // Añadir margen entre las celdas de la tabla
            table.SetWidth(UnitValue.CreatePercentValue(100)); // Asegurar que la tabla use todo el ancho disponible

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("IDEstado").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("c_estado").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Estado").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IDPais").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var estado in estadoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(estado.IDEstado.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estado.c_estado).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estado.Estado).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estado.IDPais.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            //div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)
            div.SetMargin(20); // Añadir margen en lugar de una posición fija

            document.Add(div); // Permitir que fluya con el contenido

            

        }

        private void AddEstadoContent(Document document, CEstado objEstado)
        {

            document.Add(new Paragraph($"IDEstado: {objEstado.IDEstado}"));
            document.Add(new Paragraph($"c_Estado: {objEstado.c_estado}"));

        }


        private void AddMunicipioContent(Document document, List<vista_municipio> municipioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("IDMunicipio").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("C_Municipio").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Estado").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var municipio in municipioList)
            {
                table.AddCell(new Cell().Add(new Paragraph(municipio.IDMunicipio.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(municipio.C_Municipio).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(municipio.Estado).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(municipio.Descripcion.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddMunicipioContent(Document document, vista_municipio objMunicipio)
        {

            document.Add(new Paragraph($"IDEstado: {objMunicipio.IDMunicipio}"));
            document.Add(new Paragraph($"c_Estado: {objMunicipio.C_Municipio}"));

        }



        private void AddComunidadContent(Document document, List<VComunidades> comunidadList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("id_comunidad").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Comunidad").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Municipio").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            //table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var comunidad in comunidadList)
            {
                table.AddCell(new Cell().Add(new Paragraph(comunidad.id_comunidad.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(comunidad.Comunidad).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(comunidad.Municipio).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddComunidadContent(Document document, VComunidades objComunidad)
        {

            document.Add(new Paragraph($"id_comunidad: {objComunidad.id_comunidad}"));
            document.Add(new Paragraph($"Comunidad: {objComunidad.Comunidad}"));

        }


        private void AddColoniaContent(Document document, List<CColonias> coloniaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("IDColonia").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("C_Colonia").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("C_CodigoPostal").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NomAsentamiento").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in coloniaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.IDColonia.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.C_Colonia).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.C_CodigoPostal).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.NomAsentamiento).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddColoniaContent(Document document, CColonias objColonia)
        {

            document.Add(new Paragraph($"IDColonia: {objColonia.IDColonia}"));
            document.Add(new Paragraph($"C_Colonia: {objColonia.C_Colonia}"));

        }


        private void AddCalleContent(Document document, List<CCalle> calleList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("id").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("n_usuarios").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            //table.AddHeaderCell(new Cell().Add(new Paragraph("NomAsentamiento").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in calleList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.id.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Nombre).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.n_usuarios.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                //table.AddCell(new Cell().Add(new Paragraph(colonia.NomAsentamiento).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddCalleContent(Document document, CCalle objCalle)
        {

            document.Add(new Paragraph($"id: {objCalle.id}"));
            document.Add(new Paragraph($"Nombre: {objCalle.Nombre}"));

        }


        private void AddRegionContent(Document document, List<Regiones> regionList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("id").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("n_usuarios").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            //table.AddHeaderCell(new Cell().Add(new Paragraph("NomAsentamiento").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in regionList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.idregion.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.clave_region).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Region.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                //table.AddCell(new Cell().Add(new Paragraph(colonia.NomAsentamiento).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddRegionContent(Document document, Regiones objRegion)
        {

            document.Add(new Paragraph($"idregion: {objRegion.idregion}"));
            document.Add(new Paragraph($"clave_region: {objRegion.clave_region}"));

        }


        private void AddRutasContent(Document document, List<vrutas> rutaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2,2,2,2,2,2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("id_ruta").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Ruta").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("REGION").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TomaLec").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Captura").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Calculo").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Aplicacion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cierre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in rutaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.id_ruta.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Ruta).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.REGION.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.TomaLec.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Captura.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Calculo.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Aplicacion.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Cierre.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddRutasContent(Document document, vrutas objRutas)
        {

            document.Add(new Paragraph($"id_ruta: {objRutas.id_ruta}"));
            document.Add(new Paragraph($"Ruta: {objRutas.Ruta}"));

        }



        private void AddBrigadaContent(Document document, List<CBrigadum> brigadaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Teléfono").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var brigada in brigadaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(brigada.id.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(brigada.NOMBRE).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(brigada.TELEFONO.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddBrigadaContent(Document document, CBrigadum objBrigada)
        {

            document.Add(new Paragraph($"id: {objBrigada.id}"));
            document.Add(new Paragraph($"NOMBRE: {objBrigada.NOMBRE}"));

        }


        private void AddLecturistaContent(Document document, List<CLecturista> lecturistaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Teléfono").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var lecturista in lecturistaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(lecturista.id.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(lecturista.NOMBRE).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(lecturista.TELEFONO.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddLecturistaContent(Document document, CLecturista objLecturista)
        {

            document.Add(new Paragraph($"id: {objLecturista.id}"));
            document.Add(new Paragraph($"NOMBRE: {objLecturista.NOMBRE}"));

        }

        private void AddSituacionContent(Document document, List<CSituacion> situacionList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Situacion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Algoritmo").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Tipo").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var situacion in situacionList)
            {
                table.AddCell(new Cell().Add(new Paragraph(situacion.Clave.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(situacion.Situacion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(situacion.Algoritmo.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(situacion.Tipo.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddSituacionContent(Document document, CSituacion objSituacion)
        {

            document.Add(new Paragraph($"Clave: {objSituacion.Clave}"));
            document.Add(new Paragraph($"Situacion: {objSituacion.Situacion}"));

        }

        private void AddMarcasmedidorContent(Document document, List<CMarcasmedidor> marcasList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Marca Medidor").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Digitos").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var marcas in marcasList)
            {
                table.AddCell(new Cell().Add(new Paragraph(marcas.IdMarcaMedidor.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(marcas.descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(marcas.Digitos.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddMarcasmedidorContent(Document document, CMarcasmedidor objmarcas)
        {

            document.Add(new Paragraph($"IdMarcaMedidor: {objmarcas.IdMarcaMedidor}"));
            document.Add(new Paragraph($"descripcion: {objmarcas.descripcion}"));

        }


        private void AddDiametroContent(Document document, List<CDiametro> diametroList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Diametro").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var diametro in diametroList)
            {
                table.AddCell(new Cell().Add(new Paragraph(diametro.Iddiam.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(diametro.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddDiametroContent(Document document, CDiametro objdiametro)
        {

            document.Add(new Paragraph($"Iddiam: {objdiametro.Iddiam}"));
            document.Add(new Paragraph($"Descripcion: {objdiametro.Descripcion}"));

        }


        private void AddUbicacionContent(Document document, List<CUbicacionMedidor> ubicacionList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID ubicación de Medidor").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var ubi in ubicacionList)
            {
                table.AddCell(new Cell().Add(new Paragraph(ubi.id_ubiMedidor.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ubi.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddUbicacionContent(Document document, CUbicacionMedidor objubicacion)
        {

            document.Add(new Paragraph($"id_ubiMedidor: {objubicacion.id_ubiMedidor}"));
            document.Add(new Paragraph($"Descripcion: {objubicacion.Descripcion}"));

        }


        private void AddTipoContratoContent(Document document, List<CTipocontrato> contratoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Tipo Contrato").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Tipo Contrato").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var contrato in contratoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(contrato.IDTipoContrato.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(contrato.ClaveTipoContrato).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(contrato.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddTipoContratoContent(Document document, CTipocontrato objcontrato)
        {

            document.Add(new Paragraph($"IDTipoContrato: {objcontrato.IDTipoContrato}"));
            document.Add(new Paragraph($"ClaveTipoContrato: {objcontrato.ClaveTipoContrato}"));

        }


        private void AddEstadopredioContent(Document document, List<CEstadopredio> predioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Estado Predio").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var predio in predioList)
            {
                table.AddCell(new Cell().Add(new Paragraph(predio.idEstado_Predio.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(predio.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddEstadopredioContent(Document document, CEstadopredio objpredio)
        {

            document.Add(new Paragraph($"idEstado_Predio: {objpredio.idEstado_Predio}"));
            document.Add(new Paragraph($"Descripcion: {objpredio.Descripcion}"));

        }


        private void AddEstadoTomaContent(Document document, List<EstadosToma> estadotomaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Fondo").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Mostrar").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var toma in estadotomaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(toma.Clave.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(toma.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(toma.C_Fondo).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(toma.Mostrar.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddEstadoTomaContent(Document document, EstadosToma objestadotoma)
        {

            document.Add(new Paragraph($"Clave: {objestadotoma.Clave}"));
            document.Add(new Paragraph($"Descripcion: {objestadotoma.Descripcion}"));

        }


        private void AddGiroContent(Document document, List<CGiro> giroList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Código Giro").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("código giro").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Número Usuarios").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Promedio anual").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var giro in giroList)
            {
                table.AddCell(new Cell().Add(new Paragraph(giro.IDCodGir.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(giro.codgir).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(giro.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(giro.N_Usuarios.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(giro.pro_anual.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddGiroContent(Document document, CGiro objgiro)
        {

            document.Add(new Paragraph($"IDCodGir: {objgiro.IDCodGir}"));
            document.Add(new Paragraph($"codgir: {objgiro.codgir}"));

        }


        private void AddTipoUsuarioContent(Document document, List<CTipoUsuario> tipousuarioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
        
            // Añadir las filas con los datos de la lista
            foreach (var usuario in tipousuarioList)
            {
                table.AddCell(new Cell().Add(new Paragraph(usuario.id.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(usuario.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
               
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddTipoUsuarioContent(Document document, CTipoUsuario objtipousuario)
        {

            document.Add(new Paragraph($"id: {objtipousuario.id}"));
            document.Add(new Paragraph($"Descripcion: {objtipousuario.Descripcion}"));

        }


        private void AddTipoRolesContent(Document document, List<CRoles> rolesList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2, 3 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var rol in rolesList)
            {
                table.AddCell(new Cell().Add(new Paragraph(rol.id.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(rol.nombre).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(rol.descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddTipoRolesContent(Document document, CRoles objtiporol)
        {

            document.Add(new Paragraph($"id: {objtiporol.id}"));
            document.Add(new Paragraph($"nombre: {objtiporol.nombre}"));

        }


        private void AddOficinaContent(Document document, List<COficinas> oficinaList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Oficina").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var oficina in oficinaList)
            {
                table.AddCell(new Cell().Add(new Paragraph(oficina.id_oficina.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(oficina.Oficina).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddOficinaContent(Document document, COficinas objoficina)
        {

            document.Add(new Paragraph($"id_oficina: {objoficina.id_oficina}"));
            document.Add(new Paragraph($"Oficina: {objoficina.Oficina}"));

        }


        private void AddFuenteContent(Document document, List<CFuente> fuenteList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var fuente in fuenteList)
            {
                table.AddCell(new Cell().Add(new Paragraph(fuente.id.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(fuente.NOMBRE).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddFuenteContent(Document document, CFuente objfuente)
        {

            document.Add(new Paragraph($"id: {objfuente.id}"));
            document.Add(new Paragraph($"NOMBRE: {objfuente.NOMBRE}"));

        }


        private void AddDepartamentoContent(Document document, List<vista_departamentos> departamentoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2,2,2,2,2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Departamento").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre Departamento").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Responsable").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Departamento").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Activo").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre Rol").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var departamentos in departamentoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(departamentos.idDepartamento.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Nombre_Departamento).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Responsable).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Clave_Departamento).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Activo.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(departamentos.Nombre_Rol).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddDepartamentoContent(Document document, vista_departamentos objdepartamento)
        {

            document.Add(new Paragraph($"idDepartamento: {objdepartamento.idDepartamento}"));
            document.Add(new Paragraph($"Nombre_Departamento: {objdepartamento.Nombre_Departamento}"));

        }


        private void AddConceptoContent(Document document, List<CTipoConcepto> tipoconceptoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Tipo Concepto").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
         
            // Añadir las filas con los datos de la lista
            foreach (var concepto in tipoconceptoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(concepto.idc_tipoconcepto.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.descripicion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddConceptoContent(Document document, CTipoConcepto objtipoconcepto)
        {

            document.Add(new Paragraph($"idc_tipoconcepto: {objtipoconcepto.idc_tipoconcepto}"));
            document.Add(new Paragraph($"descripicion: {objtipoconcepto.descripicion}"));

        }


        private void AddRubrosContent(Document document, List<CRubros> rubroList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3,2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Rubro").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Sistema").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var rubros in rubroList)
            {
                table.AddCell(new Cell().Add(new Paragraph(rubros.id_Rubros.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(rubros.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(rubros.Sistema.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddRubrosContent(Document document, CRubros objrubro)
        {

            document.Add(new Paragraph($"id_Rubros: {objrubro.id_Rubros}"));
            document.Add(new Paragraph($"Descripcion: {objrubro.Descripcion}"));

        }


        private void AddConceptosContent(Document document, List<vista_conceptos> conceptosList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2,2,2,2,2,2,2,2,2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Monto Inicial").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion Rubro").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion Concepto").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("AplicaIVA").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cuenta contable").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Unidad Sat").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Sat").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Porcentaje").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var concepto in conceptosList)
            {
                table.AddCell(new Cell().Add(new Paragraph(concepto.Descripcion_concepto).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.Monto_Inicial.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.Descripcion_rubro).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.descripicion_TC).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.AplicaIVA.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.cta_cont).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.unidadsat).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.clavesat).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(concepto.porcentaje.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddConceptosContent(Document document, vista_conceptos objconceptos)
        {

            document.Add(new Paragraph($"Id_Concepto: {objconceptos.Id_Concepto}"));
            document.Add(new Paragraph($"Descripcion_concepto: {objconceptos.Descripcion_concepto}"));

        }


        private void AddTipoIVAContent(Document document, List<CTipoiva> tipoIVAList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Tipo IVA").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Tasa").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion Tipo IVA").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var tipoiva in tipoIVAList)
            {
                table.AddCell(new Cell().Add(new Paragraph(tipoiva.IDTipoIva.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(tipoiva.Tasa.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(tipoiva.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
       
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddTipoIVAContent(Document document, CTipoiva objTipoIVA)
        {

            document.Add(new Paragraph($"IDTipoIva: {objTipoIVA.IDTipoIva}"));
            document.Add(new Paragraph($"Tasa: {objTipoIVA.Tasa}"));

        }


        private void AddUsoCFDIContent(Document document, List<CUsocfdi> CFDIList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Uso CFDI").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave CFDI").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion Uso CFDI").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var CFDI in CFDIList)
            {
                table.AddCell(new Cell().Add(new Paragraph(CFDI.IDUsoCFDI.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(CFDI.ClaveCFDI.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(CFDI.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddUsoCFDIContent(Document document, CUsocfdi objUsoCFDI)
        {

            document.Add(new Paragraph($"IDUsoCFDI: {objUsoCFDI.IDUsoCFDI}"));
            document.Add(new Paragraph($"ClaveCFDI: {objUsoCFDI.ClaveCFDI}"));

        }


        private void AddUsoFormaPagoContent(Document document, List<CFormapago> formapagoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Forma Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Forma Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion Uso CFDI").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var formapago in formapagoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(formapago.IDFormaPago.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(formapago.ClaveFormaPago.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(formapago.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddUsoFormaPagoContent(Document document, CFormapago objformapago)
        {

            document.Add(new Paragraph($"IDFormaPago: {objformapago.IDFormaPago}"));
            document.Add(new Paragraph($"ClaveFormaPago: {objformapago.ClaveFormaPago}"));

        }


        private void AddMetodoPagoContent(Document document, List<CMetodopago> metodopagoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Metodo Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Metodo Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion Metodo Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var metodopago in metodopagoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(metodopago.IDMetodoPago.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(metodopago.ClaveMetodoPago.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(metodopago.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddMetodoPagoContent(Document document, CMetodopago objmetodopago)
        {

            document.Add(new Paragraph($"IDMetodoPago: {objmetodopago.IDMetodoPago}"));
            document.Add(new Paragraph($"ClaveMetodoPago: {objmetodopago.ClaveMetodoPago}"));

        }


        private void AddCondicionesPagoContent(Document document, List<CCondicionesPago> conpagoList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Condiciones Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Condiciones Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion Condiciones Pago").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Dias Crédito").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var conpago in conpagoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(conpago.id_condicionesPago.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(conpago.ClaveCondicionesPago.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(conpago.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(conpago.Dias_Credito.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddCondicionesPagoContent(Document document, CCondicionesPago objconpago)
        {
            document.Add(new Paragraph($"id_condicionesPago: {objconpago.id_condicionesPago}"));
            document.Add(new Paragraph($"ClaveCondicionesPago: {objconpago.ClaveCondicionesPago}"));
        }


        private void AddRegimenFiscalContent(Document document, List<CRegimenfiscal> RegimenList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Regimen Fiscal").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Regimen Fiscal").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion ").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Aplica Fisica").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Aplica Moral").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var regimen in RegimenList)
            {
                table.AddCell(new Cell().Add(new Paragraph(regimen.IDRegimenFiscal.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(regimen.ClaveRegimenFiscal.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(regimen.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(regimen.AplicaFisica.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(regimen.AplicaMoral.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

        private void AddRegimenFiscalContent(Document document, CRegimenfiscal objregimen)
        {
            document.Add(new Paragraph($"IDRegimenFiscal: {objregimen.IDRegimenFiscal}"));
            document.Add(new Paragraph($"ClaveRegimenFiscal: {objregimen.ClaveRegimenFiscal}"));
        }


        private void AddProductoServicioContent(Document document, List<CClaveproductoservicio> servicioList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2})).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Producto Servicio").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Producto Servicio").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripcion ").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
   
            // Añadir las filas con los datos de la lista
            foreach (var producto in servicioList)
            {
                table.AddCell(new Cell().Add(new Paragraph(producto.IDProdServ.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(producto.ClaveProdServ.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(producto.Descripcion).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);
        }

        private void AddProductoServicioContent(Document document, CClaveproductoservicio objservicio)
        {
            document.Add(new Paragraph($"IDProdServ: {objservicio.IDProdServ}"));
            document.Add(new Paragraph($"ClaveProdServ: {objservicio.ClaveProdServ}"));
        }



        private void AddUnidadContent(Document document, List<CClaveunidad> unidadList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize10 = 10;
            float fontSize9 = 8;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | (2/10 * 100) = 20% | 80% (8/8=1) == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 2, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("ID Clave Unidad").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave Unidad").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Nombre").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Tipo").SetFont(font).SetFontSize(fontSize10).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var unidad in unidadList)
            {
                table.AddCell(new Cell().Add(new Paragraph(unidad.IDClaveUnidad.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.ClaveUnidad.ToString()).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.Nombre).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(unidad.Tipo).SetFont(font).SetFontSize(fontSize9)).SetBorder(Border.NO_BORDER));

            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 410, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);
        }

        private void AddUnidadContent(Document document, CClaveunidad objunidad)
        {
            document.Add(new Paragraph($"IDClaveUnidad: {objunidad.IDClaveUnidad}"));
            document.Add(new Paragraph($"ClaveUnidad: {objunidad.ClaveUnidad}"));
        }

    }


}
