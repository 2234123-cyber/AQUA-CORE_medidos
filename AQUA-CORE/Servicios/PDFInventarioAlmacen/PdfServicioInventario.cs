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
using AQUA_CORE.Models.Solicitud;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Models.Compras;
using Microsoft.AspNetCore.Components;
using OfficeOpenXml;
using SIAAPI.Reportes;

namespace AQUA_CORE.Servicios
{
    public class PdfServicioInventario : IPdfServicioInventario
    {
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private DeviceRgb ColordeReporte;

        public PdfServicioInventario(IRespositorioDatosEmpresa repositorioEmpresa)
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
                    

                    case nameof(vinventarioalmacen):
                        AddTituloContent(document, "Listado de Inventario Almacén");
                        AddInventarioAlmacenContent(document, data.Cast<vinventarioalmacen>().ToList());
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







        private void AddInventarioAlmacenContent(Document document, List<vinventarioalmacen> invenList)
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
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2, 2, 2, 2, 2, 2,2 })).UseAllAvailableWidth();

            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("DESCRIPCIÓN CONCEPTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOMBRE ALMACÉN").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("EXISTENCIA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("POR LLEGAR").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("APARTADO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("DISPONIBLE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONCEPTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("ALMACEN").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(ColordeReporte).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var colonia in invenList)
            {
                table.AddCell(new Cell().Add(new Paragraph(colonia.Des_concepto).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Nombre_almacen.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Existencia.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.PorLlegar.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Apartado.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.Disponible.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.IDConcepto.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(colonia.IDAlmacen.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

            }


            document.Add(table);

        }











    }


}
