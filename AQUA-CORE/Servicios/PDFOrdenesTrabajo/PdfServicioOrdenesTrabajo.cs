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
using static AQUA_CORE.Servicios.RepositorioOrdenes;

namespace AQUA_CORE.Servicios
{
    public class PdfServicioOrdenesTrabajo : IPdfServicioOrdenesTrabajo
    {
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private DeviceRgb ColordeReporte;

        public PdfServicioOrdenesTrabajo(IRespositorioDatosEmpresa repositorioEmpresa)
        {

            this._datosEmpresaService = repositorioEmpresa;
        }


        public async Task<byte[]> CreatePdfAsyncItext7<T>(List<T> data, string filtro, string valorFiltro, DateTime fechaInicio, DateTime fechaFinal)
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


                    case nameof(vordenestrabajo):
                        AddTituloContent(document, "Listado de Ordenes de Trabajo");
                        var ordenes = data.Cast<vordenestrabajo>().ToList();
                        AgregarTablaOrdenes(document, ordenes, filtro, valorFiltro, fechaInicio, fechaFinal);
                        break;

                    default:
                        throw new ArgumentException("Tipo de datos no soportado");
                }


                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));

                document.Close();
                return ms.ToArray();
            }
        }


        public async Task<byte[]> CreatePdfOrdenCompra<T>(List<T> data)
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


                    case nameof(vordenestrabajo):
                        AddTituloContent(document, "Listado Orden Trabajo");
                        GenerarPdfOrdenIndividual(document, data.Cast<vordenestrabajo>().ToList());
                        break;


                    default:
                        throw new ArgumentException("Tipo de datos no soportado");
                }


                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));

                document.Close();
                return ms.ToArray();
            }
        }


        public async Task<byte[]> GenerarEstadisticasPdfAsync<T>(List<T> data, string filtro)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                // Ajustar el margen inferior para que no se superponga con el pie de página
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
                    case nameof(EstadisticaTipoQuejaDto): // ← Este es el que estás pasando
                        AddTituloContent(document, "Listado Tipo de Queja");
                        GenerarEstadisticasContent(document, data.Cast<EstadisticaTipoQuejaDto>().ToList(),filtro);
                        break;

                    default:
                        throw new ArgumentException("Tipo de datos no soportado");
                }

                // Añadir pie de página
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));

                // Cerrar el documento
                document.Close();

                return ms.ToArray();
            }
        }


        public async Task<byte[]> GenerarEstadisticasRangoPdfAsync<T>(List<T> data, string filtro)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                // Ajustar el margen inferior para que no se superponga con el pie de página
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
                    case nameof(EstadisticaRangosAtrasoDto):
                        AddTituloContent(document, "Estadísticas Calidad");
                        ContenidoEstadisticasRangosAtraso(document, data.Cast<EstadisticaRangosAtrasoDto>().ToList(), filtro);
                        break;

                    default:
                       throw new ArgumentException("Tipo de datos no soportado");
                }

                // Añadir pie de página
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));

                // Cerrar el documento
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



        private void AgregarTablaOrdenes(Document document, List<vordenestrabajo> ordenes, string filtro, string valorFiltro, DateTime fechaInicio, DateTime fechaFinal)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Espacio antes del contenido
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Subtítulo con filtro y fechas en una sola línea
            string subtitulo = "Todas las órdenes";
            if (!string.IsNullOrEmpty(filtro) && !string.IsNullOrEmpty(valorFiltro))
            {
                if (filtro == "brigada")
                    subtitulo = $"Filtrado por brigada: {valorFiltro}";
                else if (filtro == "zona")
                    subtitulo = $"Filtrado por zona: {valorFiltro}";
            }

            string fechaSeleccionada = $"Fechas: {fechaInicio:dd-MM-yyyy} a {fechaFinal:dd-MM-yyyy}";
            string lineaInformativa = $"{subtitulo} | {fechaSeleccionada}";

            document.Add(new Paragraph(lineaInformativa)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(10)
                .SetItalic()
                .SetMarginBottom(10)); // espacio antes de la tabla


            // Crear la tabla
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 10, 10, 15, 15, 10, 10, 15, 15 }))
                .UseAllAvailableWidth();
            // Encabezados
            table.AddHeaderCell(new Cell().Add(new Paragraph("FOLIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CUENTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("COMUNIDAD").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FECHA ALTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FECHA Ejecución").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("COMPROMISO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("SE CUMPLIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            //table.AddHeaderCell(new Cell().Add(new Paragraph("BRIGADA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Datos
            foreach (var ord in ordenes)
            {
                table.AddCell(new Cell().Add(new Paragraph(ord.NoOrden.ToString() ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ord.Cuenta?.ToString() ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ord.Comunidad?.ToString() ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ord.Nombree?.ToString() ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ord.Fecha.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ord.FechaEjecucion.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ord.Tarea.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(ord.Status.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                //table.AddCell(new Cell().Add(new Paragraph(algoritmo.id_brigada.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }

            document.Add(table);

            // Total de órdenes al final
            string total = $"Total de órdenes: {ordenes.Count}";
            document.Add(new Paragraph(total)
                .SetTextAlignment(TextAlignment.RIGHT)
                .SetFontSize(10)
                .SetItalic()
                .SetMarginTop(10)); // espacio después de la tabla
        }




        private void GenerarPdfOrdenIndividual(Document document, List<vordenestrabajo> orden)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;
            var whiteText = new DeviceRgb(255, 255, 255);
            
            // Espacio antes del contenido
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));

            Table ordenTable = new Table(1).UseAllAvailableWidth();
            ordenTable.AddCell(new Cell().Add(new Paragraph($"ORDEN DE TRABAJO: {orden.FirstOrDefault()?.id }")
                .SetFont(font)
                .SetFontSize(11)
                .SetBold()
                .SetFontColor(ColorConstants.BLACK))
                .SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.LEFT));
            document.Add(ordenTable);



            // Espacio antes de los datos
            document.Add(new Paragraph("Datos del Usuario")
                .SetFont(font).SetFontSize(fontSize9).SetBold()
                .SetFontColor(ColorConstants.BLACK)
                .SetMarginTop(20));

            // Tabla de datos del usuario
            Table tablaUsuario = new Table(UnitValue.CreatePercentArray(new float[] { 15, 35, 15, 35 }))
                .UseAllAvailableWidth();

            // Encabezados
            tablaUsuario.AddHeaderCell(new Cell().Add(new Paragraph("CUENTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaUsuario.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaUsuario.AddHeaderCell(new Cell().Add(new Paragraph("DIRECCION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaUsuario.AddHeaderCell(new Cell().Add(new Paragraph("MUNICIPIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
          
            foreach (var proveedor in orden)
            {
                tablaUsuario.AddCell(new Cell().Add(new Paragraph(proveedor.Cuenta?.ToString() ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaUsuario.AddCell(new Cell().Add(new Paragraph(proveedor.Nombree ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaUsuario.AddCell(new Cell().Add(new Paragraph(proveedor.Direccion?.ToString() ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaUsuario.AddCell(new Cell().Add(new Paragraph(proveedor.Municipio?.ToString() ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaUsuario.AddCell(
      new Cell()
          .Add(
              new Paragraph("MONTO DE LA DEUDA ACTUAL: " + (proveedor.MontodeudaActual?.ToString() ?? ""))
                  .SetFont(font)
                  .SetFontSize(fontSize7)
          )
          .SetBorder(Border.NO_BORDER)
  );

            }

            document.Add(tablaUsuario);
            document.Add(new Paragraph("\n")); // Espacio antes de la siguiente sección

            // Datos de la orden
            document.Add(new Paragraph("Datos de la Orden")
                .SetFont(font).SetFontSize(fontSize9).SetBold()
                .SetFontColor(ColorConstants.BLACK));

            Table tablaOrden = new Table(UnitValue.CreatePercentArray(new float[] { 15, 15, 20, 15, 15, 20 }))
     .UseAllAvailableWidth();


            tablaOrden.AddHeaderCell(new Cell().Add(new Paragraph("DEPARTAMENTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaOrden.AddHeaderCell(new Cell().Add(new Paragraph("PROBLEMA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaOrden.AddHeaderCell(new Cell().Add(new Paragraph("TAREA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaOrden.AddHeaderCell(new Cell().Add(new Paragraph("BRIGADA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaOrden.AddHeaderCell(new Cell().Add(new Paragraph("RESULTADO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaOrden.AddHeaderCell(new Cell().Add(new Paragraph("OBSERVACION").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            foreach (var proveedor in orden)
            {
                tablaOrden.AddCell(new Cell().Add(new Paragraph(proveedor.Departamento ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaOrden.AddCell(new Cell().Add(new Paragraph(proveedor.Problema ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaOrden.AddCell(new Cell().Add(new Paragraph(proveedor.Tarea?.ToString() ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaOrden.AddCell(new Cell().Add(new Paragraph(proveedor.Brigada?.ToString() ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaOrden.AddCell(new Cell().Add(new Paragraph(proveedor.Resultado?.ToString() ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaOrden.AddCell(new Cell().Add(new Paragraph(proveedor.Observacion?.ToString() ?? "").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }

            document.Add(tablaOrden);

            document.Add(new Paragraph("Datos Complementarios")
    .SetFont(font).SetFontSize(fontSize9).SetBold()
    .SetFontColor(ColorConstants.BLACK));

            Table tablaExtras = new Table(UnitValue.CreatePercentArray(new float[] { 25, 25, 25, 25 }))
                .UseAllAvailableWidth();

            // Encabezados
            tablaExtras.AddHeaderCell(new Cell().Add(new Paragraph("Marca Medidor").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaExtras.AddHeaderCell(new Cell().Add(new Paragraph("Ubicación Medidor").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaExtras.AddHeaderCell(new Cell().Add(new Paragraph("Vehículo").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            tablaExtras.AddHeaderCell(new Cell().Add(new Paragraph("Fuente").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(whiteText)).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            foreach (var proveedor in orden)
            {
                tablaExtras.AddCell(new Cell().Add(new Paragraph(proveedor.MarcaMedidor ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaExtras.AddCell(new Cell().Add(new Paragraph(proveedor.Ubicacion_Medidor ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaExtras.AddCell(new Cell().Add(new Paragraph(proveedor.Automovil ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                tablaExtras.AddCell(new Cell().Add(new Paragraph(proveedor.Fuente ?? "N/A").SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));


                tablaExtras.AddCell(
    new Cell()
        .Add(new Paragraph("RESULTADO")
        .SetFont(font)
        .SetFontSize(fontSize7)
        .SetBold())
        .SetBorder(Border.NO_BORDER)
);

            }

            document.Add(tablaExtras);
            document.Add(new Paragraph("\n")); // Espacio antes de la siguiente sección

        }



        private void GenerarEstadisticasContent(Document document, List<EstadisticaTipoQuejaDto> estadisticas, string filtro)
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
            document.Add(new Paragraph(filtro).SetFont(font).SetFontSize(10).SetBold());


            // Crear la tabla, especificando el número de columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 3, 4, 2, 2, 2, 2}))
                .UseAllAvailableWidth();

            // Encabezados de la tabla
            table.AddHeaderCell(new Cell().Add(new Paragraph("Departamento").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Problema").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Recibidas").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cumplidas a Tiempo").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cumplidas Fuera de Tiempo").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("No Realizadas").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
               .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            // Añadir las filas con los datos de las estadísticas
            foreach (var estadistica in estadisticas)
            {
                table.AddCell(new Cell().Add(new Paragraph(estadistica.Departamento).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estadistica.Problema).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estadistica.Recibidas.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estadistica.CumplidasEnTiempo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estadistica.CumplidasFueraTiempo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(estadistica.NoRealizadas.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }

            // Agregar la tabla al documento
            document.Add(table);
        }



    
        public void ContenidoEstadisticasRangosAtraso(Document document, List<EstadisticaRangosAtrasoDto> estadisticas, string filtro)
        {

            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;


            // Espaciado
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph(filtro).SetFont(font).SetFontSize(10).SetBold());


            // Tabla
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 4, 4, 2, 2, 2, 2, 2, 2, 2, 2 }))
                .UseAllAvailableWidth();

           
                // Encabezados
            table.AddHeaderCell(new Cell().Add(new Paragraph("Departamento").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                    .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Problema").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("En Tiempo").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("1-7 días").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("8-15 días").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("16-21 días").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("22-30 días").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph(">30 días").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
                .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("No realizada").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
            .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE))
            .SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Cuerpo
            foreach (var e in estadisticas)
            {
                table.AddCell(new Cell().Add(new Paragraph(e.Departamento).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.Problema).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.EnTiempo.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.Rango1_7.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.Rango8_15.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.Rango16_21.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.Rango22_30.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.RangoMas30.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.NoRealizadas.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(e.Total.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
            }


            document.Add(table);
        }




    }


}
