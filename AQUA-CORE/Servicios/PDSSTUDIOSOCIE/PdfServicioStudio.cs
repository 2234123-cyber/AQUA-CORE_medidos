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
using AQUA_CORE.Models.rh;

using Microsoft.AspNetCore.Components;
using OfficeOpenXml;
using SIAAPI.Reportes;
using System.Globalization;

namespace AQUA_CORE.Servicios
{
    public class PdfServicioStudio : IPdfServicioStudio
    {
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private DeviceRgb ColordeReporte;

        public PdfServicioStudio(IRespositorioDatosEmpresa repositorioEmpresa)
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


                    //case nameof(vinventarioalmacen):
                    //    AddTituloContent(document, "Listado Estudio Socieconomico");
                    //    CreatePdfEstudioAsync(document, data.Cast<Socioeconomico>().ToList());
                    //    break;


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
            int r = color.Red;
            int g = color.Green;
            int b = color.Blue;
            ColordeReporte = new DeviceRgb(r, g, b);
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

            Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();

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




        public async Task<byte[]> CreatePdfEstudioAsync(SocioEstudioCreateVM vm)
        {
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf, PageSize.LETTER);

            document.SetMargins(50, 50, 70, 50);

            var font = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
            pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));

            await AgregarLogoAsync(document);
            await AddEncabezadoEmpresaContent(document);

            AddTituloContent(document, "Estudio Socioeconómico");
            document.Add(new Paragraph("\n\n\n"));
            document.Add(new Paragraph("\n\n\n"));

            // Secciones
            AddEstudio_Solicitante(document, vm.Estudio);
            document.Add(new Paragraph("").SetMarginTop(6));

            AddEstudio_Vivienda(document, vm.Vivienda);
            document.Add(new Paragraph("").SetMarginTop(6));

            AddEstudio_Gastos(document, vm.Gastos);
            document.Add(new Paragraph("").SetMarginTop(6));

            AddEstudio_Salud(document, vm.Salud, vm.SaludFamilia ?? new List<SocioSaludFamiliar>());
            document.Add(new Paragraph("").SetMarginTop(6));

            AddEstudio_Apoyos(document, vm.Apoyos ?? new SocioApoyos());
            document.Add(new Paragraph("").SetMarginTop(6));

            AddEstudio_Verificacion(document, vm.Verificacion ?? new SocioVerificacion());
            document.Add(new Paragraph("").SetMarginTop(6));

            AddEstudio_Integrantes(document, vm.Integrantes ?? new List<SocioIntegrante>());

            document.Close();
            return ms.ToArray();
        }

        // =====================
        // Helpers de texto/formatos
        // =====================
        private static string Txt(string? s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();
        private static string IntTxt(int? n) => n.HasValue ? n.Value.ToString() : "—";
        private static string DateTxt(DateTime? d) => d.HasValue ? d.Value.ToString("dd/MM/yyyy") : "—";
        private static string MoneyMx(decimal? n)
        {
            var mx = CultureInfo.GetCultureInfo("es-MX");
            return (n ?? 0m).ToString("C", mx);
        }

        // =====================
        // Celdas utilitarias
        // =====================
        private Cell HeaderCell(string text, iText.Kernel.Font.PdfFont f, DeviceRgb color, int colSpan = 1)
        {
            return new Cell(1, colSpan)
                .Add(new Paragraph(text).SetFont(f).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(color)
                .SetBorder(Border.NO_BORDER)
                .SetPadding(6);
        }
        private static Cell LabelCell(string text, iText.Kernel.Font.PdfFont f)
        {
            return new Cell().Add(new Paragraph(text).SetFont(f).SetBold().SetFontSize(9))
                             .SetBorder(Border.NO_BORDER)
                             .SetBackgroundColor(new DeviceRgb(248, 249, 250)) // bg-light
                             .SetPadding(4);
        }
        private static Cell ValueCell(string text, iText.Kernel.Font.PdfFont f, TextAlignment align = TextAlignment.LEFT)
        {
            return new Cell().Add(new Paragraph(text).SetFont(f).SetFontSize(9))
                             .SetBorder(Border.NO_BORDER)
                             .SetTextAlignment(align)
                             .SetPadding(4);
        }
        private static Cell HeadCell(string text)
        {
            return new Cell().Add(new Paragraph(text).SetBold().SetFontSize(9).SetFontColor(ColorConstants.WHITE))
                             .SetBackgroundColor(new DeviceRgb(100, 116, 139))
                             .SetBorder(Border.NO_BORDER)
                             .SetPadding(4);
        }
        private static Cell BodyCell(string text, TextAlignment align = TextAlignment.LEFT)
        {
            return new Cell().Add(new Paragraph(text).SetFontSize(9))
                             .SetBorder(Border.NO_BORDER)
                             .SetTextAlignment(align)
                             .SetPadding(4);
        }

        // =====================
        // Sección: Solicitante (Socioeconomico)
        // =====================
        private void AddEstudio_Solicitante(Document doc, Socioeconomico e)
        {
            var f = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
            var t = new Table(UnitValue.CreatePercentArray(new float[] { 28, 72 })).UseAllAvailableWidth();

            t.AddCell(HeaderCell("Solicitante", f, ColordeReporte, 2));

            t.AddCell(LabelCell("Cuenta", f)); t.AddCell(ValueCell(e?.cuenta.ToString() ?? "—", f));
            t.AddCell(LabelCell("Nombre completo", f)); t.AddCell(ValueCell(Txt(e?.nombre_solicitante), f));
            t.AddCell(LabelCell("Fecha de nacimiento", f)); t.AddCell(ValueCell(DateTxt(e?.FechaNacimiento), f));
            t.AddCell(LabelCell("Edad", f)); t.AddCell(ValueCell(e?.Edad?.ToString() ?? "—", f));
            t.AddCell(LabelCell("Celular", f)); t.AddCell(ValueCell(Txt(e?.Celular), f));
            t.AddCell(LabelCell("Teléfono", f)); t.AddCell(ValueCell(Txt(e?.Telefono), f));

            t.AddCell(LabelCell("Calle / Nº", f));
            t.AddCell(ValueCell($"{Txt(e?.Calle)}  {Txt(e?.NumExt)}  {Txt(e?.NumInt)}", f));

            t.AddCell(LabelCell("Colonia / CP", f));
            t.AddCell(ValueCell($"{Txt(e?.Colonia)}  CP {Txt(e?.CP)}", f));

            t.AddCell(LabelCell("Comunidad / Municipio / Estado", f));
            t.AddCell(ValueCell($"{Txt(e?.Comunidad)}  ·  {Txt(e?.Municipio)}  ·  {Txt(e?.Estado)}", f));

            t.AddCell(LabelCell("Cabeza de familia", f)); t.AddCell(ValueCell(Txt(e?.CabezaFamilia), f));
            t.AddCell(LabelCell("Estado civil", f)); t.AddCell(ValueCell(Txt(e?.EstadoCivil), f));
            t.AddCell(LabelCell("Discapacidad", f)); t.AddCell(ValueCell(Txt(e?.Discapacidad), f));
            t.AddCell(LabelCell("Tenencia vivienda", f)); t.AddCell(ValueCell(Txt(e?.TenenciaVivienda), f));
            t.AddCell(LabelCell("Ingreso mensual (solicitante)", f));
            t.AddCell(ValueCell(MoneyMx(e?.IngresoMensual /* o e?.ingreso_mensual */), f));

            t.AddCell(LabelCell("Observaciones", f)); t.AddCell(ValueCell(Txt(e?.Observaciones), f));
            t.AddCell(LabelCell("Fecha de levantamiento", f)); t.AddCell(ValueCell(DateTxt(e?.fecha_levantamiento), f));

            doc.Add(t);
        }

        // =====================
        // Sección: Vivienda (SocioVivienda)
        // =====================
        private void AddEstudio_Vivienda(Document doc, SocioVivienda v)
        {
            var f = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
            var t = new Table(UnitValue.CreatePercentArray(new float[] { 28, 72 })).UseAllAvailableWidth();

            t.AddCell(HeaderCell("Vivienda", f, ColordeReporte, 2));

            t.AddCell(LabelCell("Tipo de vivienda", f)); t.AddCell(ValueCell(Txt(v?.tipo_vivienda), f));
            t.AddCell(LabelCell("Plantas / Recámaras / Baños", f)); t.AddCell(ValueCell($"{IntTxt(v?.plantas)} / {IntTxt(v?.no_recamaras)} / {IntTxt(v?.no_banos)}", f));

            var espacios = new List<string>();
            if (v?.tiene_sala == true) espacios.Add("Sala");
            if (v?.tiene_comedor == true) espacios.Add("Comedor");
            if (v?.tiene_cocina == true) espacios.Add("Cocina");
            if (v?.tiene_patio == true) espacios.Add("Patio");
            if (v?.tiene_cochera == true) espacios.Add("Cochera");

            t.AddCell(LabelCell("Espacios", f)); t.AddCell(ValueCell(espacios.Any() ? string.Join(" · ", espacios) : "—", f));
            t.AddCell(LabelCell("Piso / Techo", f)); t.AddCell(ValueCell($"{Txt(v?.piso)} / {Txt(v?.techo)}", f));
            t.AddCell(LabelCell("Automóvil", f)); t.AddCell(ValueCell(Txt(v?.automovil), f));
            t.AddCell(LabelCell("Condición", f)); t.AddCell(ValueCell(Txt(v?.condicion_vivienda), f));

            var servicios = new List<string>();
            if (v?.srv_energia_electrica == true) servicios.Add("Electricidad");
            if (v?.srv_drenaje == true) servicios.Add("Drenaje");
            if (v?.srv_agua_potable == true) servicios.Add("Agua");
            if (v?.srv_instalacion_gas == true) servicios.Add("Gas");
            if (v?.srv_telefono_fijo == true) servicios.Add("Teléfono");
            if (v?.srv_telefono_celular == true) servicios.Add("Celular");
            if (v?.srv_internet == true) servicios.Add("Internet");

            t.AddCell(LabelCell("Servicios", f)); t.AddCell(ValueCell(servicios.Any() ? string.Join(" · ", servicios) : "—", f));

            var eq = new List<string>();
            if (v?.eq_television == true) eq.Add("TV");
            if (v?.eq_microondas == true) eq.Add("Microondas");
            if (v?.eq_radio_stereo == true) eq.Add("Radio");
            if (v?.eq_computadora == true) eq.Add("Computadora");
            if (v?.eq_videojuegos == true) eq.Add("Videojuegos");
            if (v?.eq_refrigerador == true) eq.Add("Refrigerador");
            if (v?.eq_lavadora == true) eq.Add("Lavadora");
            if (v?.eq_sala == true) eq.Add("Sala");
            if (v?.eq_comedor == true) eq.Add("Comedor");

            t.AddCell(LabelCell("Equipamiento", f)); t.AddCell(ValueCell(eq.Any() ? string.Join(" · ", eq) : "—", f));
            t.AddCell(LabelCell("Especificación del espacio", f)); t.AddCell(ValueCell(Txt(v?.especificacion_espacio), f));

            doc.Add(t);
        }

        // =====================
        // Sección: Gastos (SocioGastos)
        // =====================
        private void AddEstudio_Gastos(Document doc, SocioGastos g)
        {
            var f = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
            var mx = CultureInfo.GetCultureInfo("es-MX");
            var t = new Table(UnitValue.CreatePercentArray(new float[] { 25, 25, 25, 25 })).UseAllAvailableWidth();

            t.AddCell(HeaderCell("Gastos mensuales", f, ColordeReporte, 4));

            void Pair(string label, decimal? val) { t.AddCell(LabelCell(label, f)); t.AddCell(ValueCell(MoneyMx(val), f)); }

            Pair("Alimentación", g?.alimentacion);
            Pair("Transporte", g?.transporte);
            Pair("Gas", g?.gas);
            Pair("Plan celular", g?.plan_celular);
            Pair("Educación", g?.educacion);
            Pair("Combustible", g?.combustible);
            Pair("Renta", g?.renta);
            Pair("Luz", g?.luz);
            Pair("Ropa/Calzado", g?.ropa_calzado);
            Pair("Diversiones", g?.diversiones);
            Pair("Servicios TV", g?.servicios_tv);
            Pair("Agua", g?.agua);
            Pair("Internet", g?.internet);
            Pair("Ahorros/Tandas", g?.ahorros_tandas);

            t.AddCell(LabelCell("Otro (descripción)", f)); t.AddCell(ValueCell(Txt(g?.otros_descripcion), f));
            t.AddCell(LabelCell("Otro (monto)", f)); t.AddCell(ValueCell(MoneyMx(g?.otros_monto), f));

            decimal total =
                (g?.alimentacion ?? 0) + (g?.transporte ?? 0) + (g?.gas ?? 0) + (g?.plan_celular ?? 0) +
                (g?.educacion ?? 0) + (g?.combustible ?? 0) + (g?.renta ?? 0) + (g?.luz ?? 0) +
                (g?.ropa_calzado ?? 0) + (g?.diversiones ?? 0) + (g?.servicios_tv ?? 0) +
                (g?.agua ?? 0) + (g?.internet ?? 0) + (g?.ahorros_tandas ?? 0) + (g?.otros_monto ?? 0);

            t.AddCell(new Cell(1, 3).Add(new Paragraph("Total mensual").SetBold())
                   .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT));
            t.AddCell(new Cell(1, 1).Add(new Paragraph(total.ToString("C", mx)).SetBold())
                   .SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.LEFT));

            doc.Add(t);
        }

        // =====================
        // Sección: Salud (SocioSalud + List<SocioSaludFamiliar>)
        // =====================
        private void AddEstudio_Salud(Document doc, SocioSalud s, List<SocioSaludFamiliar> famList)
        {
            var f = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
            var t = new Table(UnitValue.CreatePercentArray(new float[] { 28, 72 })).UseAllAvailableWidth();

            t.AddCell(HeaderCell("Salud", f, ColordeReporte, 2));

            var servicios = new List<string>();
            if (s?.srv_imss == true) servicios.Add("IMSS");
            if (s?.srv_issste == true) servicios.Add("ISSSTE");
            if (s?.srv_seguro_bienestar == true) servicios.Add("Seguro Bienestar");
            if (s?.srv_particular == true) servicios.Add("Particular");

            t.AddCell(LabelCell("Servicios de salud", f)); t.AddCell(ValueCell(servicios.Any() ? string.Join(" · ", servicios) : "—", f));

            var enf = new List<string>();
            if (s?.enf_cancer == true) enf.Add("Cáncer");
            if (s?.enf_presion_baja == true) enf.Add("Presión baja");
            if (s?.enf_cardiopata == true) enf.Add("Cardiópata");
            if (s?.enf_hipertension == true) enf.Add("Hipertensión");
            if (s?.enf_cardiacos == true) enf.Add("Cardiacos");
            if (s?.enf_alzheimer == true) enf.Add("Alzheimer");
            if (s?.enf_epilepsia == true) enf.Add("Epilepsia");
            if (s?.enf_renales == true) enf.Add("Renales");
            if (s?.enf_diabetes == true) enf.Add("Diabetes");

            t.AddCell(LabelCell("Enfermedades en la familia", f)); t.AddCell(ValueCell(enf.Any() ? string.Join(" · ", enf) : "—", f));
            t.AddCell(LabelCell("Otros", f)); t.AddCell(ValueCell(Txt(s?.enf_otros_texto), f));

            doc.Add(t);

            // Tabla: Enfermedades por familiar
            var famTable = new Table(UnitValue.CreatePercentArray(new float[] { 40, 40, 20 })).UseAllAvailableWidth();
            famTable.AddHeaderCell(HeadCell("Nombre completo"));
            famTable.AddHeaderCell(HeadCell("Enfermedad"));
            famTable.AddHeaderCell(HeadCell("Parentesco"));

            if (famList != null && famList.Any())
            {
                foreach (var x in famList)
                {
                    famTable.AddCell(BodyCell(Txt(x?.nombre_completo)));
                    famTable.AddCell(BodyCell(Txt(x?.enfermedad)));
                    famTable.AddCell(BodyCell(Txt(x?.parentesco)));
                }
            }
            else
            {
                famTable.AddCell(new Cell(1, 3).Add(new Paragraph("Sin registros"))
                                 .SetBorder(Border.NO_BORDER).SetFontColor(ColorConstants.GRAY));
            }

            doc.Add(famTable);
        }


        // =====================
        // Sección: APOOYOS (List<Socioapoyo>)
        // =====================
        private void AddEstudio_Apoyos(Document doc, SocioApoyos a)
        {
            var f = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            var t = new Table(UnitValue.CreatePercentArray(new float[] { 28, 72 })).UseAllAvailableWidth();

            t.AddCell(HeaderCell("Apoyos", f, ColordeReporte, 2));

            string SiNo(bool? v) => v == true ? "Sí" : "No";

            t.AddCell(LabelCell("¿Recibió apoyo?", f));
            t.AddCell(ValueCell(Txt(a?.recibio_apoyo), f)); // ✅ compatible con string
            t.AddCell(LabelCell("Tipo de apoyo", f));
            t.AddCell(ValueCell(Txt(a?.tipo_apoyo), f));
            t.AddCell(LabelCell("Monto del apoyo", f));
            t.AddCell(ValueCell(MoneyMx(a?.monto_apoyo), f));
            t.AddCell(LabelCell("¿Otro familiar recibe apoyo?", f));
            t.AddCell(ValueCell(Txt(a?.otro_familiar_apoyo), f));
            t.AddCell(LabelCell("Familiar que recibe", f));
            t.AddCell(ValueCell(Txt(a?.familiar_que_recibe), f));
            t.AddCell(LabelCell("Otro familiar", f));
            t.AddCell(ValueCell(Txt(a?.otro_familiar), f));
            t.AddCell(LabelCell("Diagnóstico", f));
            t.AddCell(ValueCell(Txt(a?.diagnostico), f));


            doc.Add(t);
        }

        // =====================
        // Sección: Verificación (SocioVerificacion)
        // =====================
        private void AddEstudio_Verificacion(Document doc, SocioVerificacion v)
        {
            var f = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            var t = new Table(UnitValue.CreatePercentArray(new float[] { 28, 72 })).UseAllAvailableWidth();

            t.AddCell(HeaderCell("Verificación", f, ColordeReporte, 2));

            // Mostrar bonito los valores del ENUM de BD
            string Pretty(string? metodo)
            {
                return (metodo ?? "OFICINA") switch
                {
                    "OFICINA" => "OFICINA",
                    "VISITA_DOMICILIARIA" => "VISITA DOMICILIARIA",
                    "VISITA_COLATERAL" => "VISITA COLATERAL",
                    _ => metodo ?? "OFICINA"
                };
            }

            t.AddCell(LabelCell("Método de verificación", f));
            t.AddCell(ValueCell(Pretty(v?.Metodo), f));

            t.AddCell(LabelCell("Observaciones", f));
            t.AddCell(ValueCell(string.IsNullOrWhiteSpace(v?.Observaciones) ? "—" : v!.Observaciones!, f));

            doc.Add(t);
        }


        // =====================
        // Sección: Integrantes (List<SocioIntegrante>)
        // =====================
        private void AddEstudio_Integrantes(Document doc, List<SocioIntegrante> integrantes)
        {
            var f = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
            var mx = CultureInfo.GetCultureInfo("es-MX");

            var header = new Table(UnitValue.CreatePercentArray(new float[] { 28, 72 })).UseAllAvailableWidth();
            header.AddCell(HeaderCell("Integrantes del hogar", f, ColordeReporte, 2));
            doc.Add(header);

            var grid = new Table(UnitValue.CreatePercentArray(new float[] { 28, 10, 18, 18, 16, 10 })).UseAllAvailableWidth();
            grid.AddHeaderCell(HeadCell("Nombre"));
            grid.AddHeaderCell(HeadCell("Edad"));
            grid.AddHeaderCell(HeadCell("Parentesco"));
            grid.AddHeaderCell(HeadCell("Escolaridad"));
            grid.AddHeaderCell(HeadCell("Ocupación"));
            grid.AddHeaderCell(HeadCell("Ingreso"));

            if (integrantes != null && integrantes.Any())
            {
                foreach (var i in integrantes)
                {
                    grid.AddCell(BodyCell(Txt(i?.nombre)));
                    grid.AddCell(BodyCell(i?.edad?.ToString() ?? "—"));
                    grid.AddCell(BodyCell(Txt(i?.parentesco)));
                    grid.AddCell(BodyCell(Txt(i?.escolaridad)));
                    grid.AddCell(BodyCell(Txt(i?.ocupacion)));
                    grid.AddCell(BodyCell((i?.ingreso_mensual ?? 0m).ToString("C", mx), TextAlignment.RIGHT));
                }

                var total = integrantes.Sum(x => x?.ingreso_mensual ?? 0m);
                grid.AddCell(new Cell(1, 5).Add(new Paragraph("Total ingresos")).SetBorder(Border.NO_BORDER)
                           .SetTextAlignment(TextAlignment.RIGHT).SetBold());
                grid.AddCell(new Cell(1, 1).Add(new Paragraph(total.ToString("C", mx))).SetBorder(Border.NO_BORDER)
                           .SetTextAlignment(TextAlignment.RIGHT).SetBold());
            }
            else
            {
                grid.AddCell(new Cell(1, 6).Add(new Paragraph("Sin integrantes capturados"))
                           .SetBorder(Border.NO_BORDER).SetFontColor(ColorConstants.GRAY));
            }

            doc.Add(grid);
        }

    }

}
