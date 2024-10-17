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
using iText.Kernel.Geom;
using AQUA_CORE.Controllers;
using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Models.Solicitud;
using AQUA_CORE.Models.Compras;
using Microsoft.AspNetCore.Components;
using OfficeOpenXml;
using SIAAPI.Reportes;

namespace AQUA_CORE.Servicios
{
    public class PdfServicioCompras : IPdfServicioCompras
    {
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;

        public PdfServicioCompras(IRespositorioDatosEmpresa repositorioEmpresa)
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
                    

                    case nameof(vproveedor):
                        AddTituloContent(document, "Listado de Proveedor");
                        AddProveedoresContent(document, data.Cast<vproveedor>().ToList());
                        break;
                  

                    default:
                        throw new ArgumentException("Tipo de datos no soportado");
                }


                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));

                document.Close();
                return ms.ToArray();
            }
        }

      
        public async Task<byte[]> CreatePdfRequi(List<VEncrequisicion> requisiciones, List<VDetrequisicion> detrequi)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                document.SetMargins(50, 50, 70, 50);

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    // Si el logo no se carga correctamente
                    return null;
                }
                // Agregar la imagen al documento
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                //document.Add(imagen);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);
                await AgregarLogoAsync(document);
                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Listado de Requisición");

                foreach (var requisicion in requisiciones)
                {
                    // Agregar encabezado y contenido de la requisición
                    AddEncabezadoRequiContent(document, requisicion);
                    AddRequisicionContent(document, requisicion, ColordeReporte);

                    // Separador
                    document.Add(new Paragraph("\n"));

                    // Filtrar los detalles correspondientes a esta requisición
                    var detallesFiltrados = detrequi.Where(d => d.IDRequisicion == requisicion.IDRequisicion).ToList();

                    // Agregar los detalles de la requisición
                    AddDetallesRequisicionContent(document, detallesFiltrados, ColordeReporte);

                    // Agregar totales de la requisición
                    AddTotalesContent(document, requisicion);
                }

                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));
                document.Close();
                return ms.ToArray();
            }
        }

        public async Task<byte[]> CreatePdfOrdenCompra(List<Vencordencompra> compras, List<vdetordencompra> detcompra)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                document.SetMargins(50, 50, 70, 50);
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    // Si el logo no se carga correctamente
                    return null;
                }
                // Agregar la imagen al documento
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                //document.Add(imagen);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);
                await AgregarLogoAsync(document);
                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Listado de Orden Compra");

                foreach (var compra in compras)
                {
                    // Agregar encabezado y contenido de la requisición
                    AddEncabezadoCompraContent(document, compra);
                    AddCompraContent(document, compra, ColordeReporte);

                    // Separador
                    document.Add(new Paragraph("\n"));

                    // Filtrar los detalles correspondientes a esta requisición
                    var detallesFiltrados = detcompra.Where(d => d.IDOrdencompra == compra.IDOrdenCompra).ToList();

                    // Agregar los detalles de la requisición
                    AddDetallesCompraContent(document, detallesFiltrados, ColordeReporte);

                    // Agregar totales de la requisición
                    AddTotalesContent(document, compra);
                }

                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));
                document.Close();
                return ms.ToArray();
            }
        }






        public async Task<byte[]> CreatePdfRecepcion(List<vencrecepcion> recepciones, List<vdetrecepcion> detrecep)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                document.SetMargins(50, 50, 70, 50);
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    // Si el logo no se carga correctamente
                    return null;
                }
                // Agregar la imagen al documento
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                //document.Add(imagen);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);
                await AgregarLogoAsync(document);
                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Listado de Recepcion");

                foreach (var recep in recepciones)
                {
                    // Agregar encabezado y contenido de la requisición
                    AddEncabezadoRecepContent(document, recep);
                    AddRecepcionContent(document, recep, ColordeReporte);

                    // Separador
                    document.Add(new Paragraph("\n"));

                    // Filtrar los detalles correspondientes a esta requisición
                    var detallesFiltrados = detrecep.Where(d => d.idrecepcion == recep.idrecepcion).ToList();

                    // Agregar los detalles de la requisición
                    AddDetallesRecepcionContent(document, detallesFiltrados, ColordeReporte);

                    // Agregar totales de la requisición
                    AddTotalesContent(document, recep);
                }

                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new FooterEventHandler(document, font, 10));
                document.Close();
                return ms.ToArray();
            }
        }



        public async Task<byte[]> CreatePdfDevolucion(List<vencdevolucion> devoluciones, List<vdetdevolucion> detdevo)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                document.SetMargins(50, 50, 70, 50);
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    // Si el logo no se carga correctamente
                    return null;
                }
                // Agregar la imagen al documento
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                //document.Add(imagen);
                int r = color.Red;
                int g = color.Green;
                int b = color.Blue;
                DeviceRgb ColordeReporte = new DeviceRgb(r, g, b);
                await AgregarLogoAsync(document);
                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Listado de Devolución");

                foreach (var devolucion in devoluciones)
                {
                    // Agregar encabezado y contenido de la devolucion
                    AddEncabezadoDevolucionContent(document, devolucion);
                    AddDevoluciónContent(document, devolucion, ColordeReporte);

                    // Separador
                    document.Add(new Paragraph("\n"));

                    // Filtrar los detalles correspondientes a esta devolucion
                    var detallesFiltrados = detdevo.Where(d => d.iddevolucion == devolucion.iddevolucion).ToList();

                    // Agregar los detalles de la devolucion
                    AddDetallesDevolucionContent(document, detallesFiltrados, ColordeReporte);

                    // Agregar totales de la devolucion
                    AddTotalesDevolucionContent(document, devolucion);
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
        
       

        private void AddProveedoresContent(Document document, List<vproveedor> proveedorList)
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

            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2, 2,2,2,2,2,2,2,2,2,2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("CFDI").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("RÉGIMEN FISCAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("EMPRESA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CP").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("ESTADO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PAÍS").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MONEDA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FORMA PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("STATUS").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PRODUCTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TELÉFONO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("RFC").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var proveedor in proveedorList)
            {
                table.AddCell(new Cell().Add(new Paragraph(proveedor.UsoCFDI).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.RegimenFiscal).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.Empresa.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.CP.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.Estado.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.Pais.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.Moneda.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.FormaPago.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.Status.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.Producto.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.Telefonouno.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(proveedor.RFC.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));


            }
            document.Add(table);
        }


        private void AddEncabezadoRequiContent(Document document, VEncrequisicion requisicion)
        {
            // Crear una tabla para el encabezado
            Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2 })).UseAllAvailableWidth();

            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Celda para la información de la requisición
            Cell infoCell = new Cell()
                .Add(new Paragraph("REQUISICIÓN NÚM: " + requisicion.IDRequisicion).SetFontSize(12).SetBold())
                .Add(new Paragraph("Fecha: " + requisicion.Fecha.ToShortDateString()).SetFontSize(10))
                .Add(new Paragraph("Fecha en la que se requiere: " + requisicion.FechaRequiere.ToShortDateString()).SetFontSize(10))
                .Add(new Paragraph("PROVEEDOR: " + requisicion.Proveedor).SetFontSize(10).SetBold())
                .SetBorder(Border.NO_BORDER);

            headerTable.AddCell(infoCell);

            // Añadir la tabla del encabezado al documento
            document.Add(headerTable);

            // Línea separadora
            document.Add(new Paragraph("\n"));
        }




        private void AddRequisicionContent(Document document, VEncrequisicion requisicion, DeviceRgb color)
        {
            // Definir la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 3, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Primera fila de la tabla (Encabezados)
            table.AddHeaderCell(new Cell().Add(new Paragraph("USO DE CFDI").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(color).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MÉTODO DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONDICIONES DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FORMA DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TIPO DE CAMBIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Segunda fila con los valores de la requisición
            table.AddCell(new Cell().Add(new Paragraph(requisicion.UsoCFDI).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(requisicion.MetodoPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(requisicion.CondicionesPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(requisicion.FormaPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(requisicion.TipoCambio.ToString()).SetFont(font).SetFontSize(fontSize7)));

            // Añadir la tabla al documento
            document.Add(table);
        }



        private void AddDetallesRequisicionContent(Document document, List<VDetrequisicion> detrequiList, DeviceRgb color)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1, 1, 1,1,1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar encabezados
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONCEPTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CANTIDAD").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PRECIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE IVA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE TOTAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            foreach (var detrequi in detrequiList)
            {
                table.AddCell(new Cell().Add(new Paragraph(detrequi.Concepto.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrequi.Nota).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrequi.Cantidad.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrequi.Costo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrequi.Importe.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrequi.ImporteIVA.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrequi.ImporteTotal.ToString()).SetFont(font).SetFontSize(fontSize7)));

            }
            // Añadir la tabla al documento
            document.Add(table);

        }


        private void AddTotalesContent(Document document, VEncrequisicion requisicion)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;

            // Espacio para evitar superposición con el contenido anterior
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Párrafo para el Subtotal
            Paragraph subtotalParagraph = new Paragraph("Subtotal: " + requisicion.Subtotal.ToString("C")).SetFont(font).SetFontSize(fontSize9)
                .SetTextAlignment(TextAlignment.RIGHT) // Alineado a la derecha
                .SetBold();
            document.Add(subtotalParagraph);

           
            Paragraph ivaParagraph = new Paragraph("IVA: " + requisicion.IVA.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(ivaParagraph);

         
            Paragraph totalParagraph = new Paragraph("Total: " + requisicion.Total.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(totalParagraph);

            // Espacio adicional al final
            document.Add(new Paragraph("\n").SetFontSize(12));
        }








        private void AddEncabezadoCompraContent(Document document, Vencordencompra compra)
        {
            // Crear una tabla para el encabezado
            Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2 })).UseAllAvailableWidth();

            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Celda para la información de la requisición
            Cell infoCell = new Cell()
                .Add(new Paragraph("ORDEN DE COMPRA NÚM: " + compra.IDOrdenCompra).SetFontSize(10).SetBold())
                .Add(new Paragraph("FECHA: " + compra.Fecha.ToShortDateString()).SetFontSize(8))
                .Add(new Paragraph("FECHA EN LA QUE SE REQUIERE: " + compra.FechaRequiere.ToShortDateString()).SetFontSize(8))
                .Add(new Paragraph("PROVEEDOR: " + compra.Proveedor).SetFontSize(8).SetBold())
                .Add(new Paragraph("Entregar en: " + compra.Entregaren).SetFontSize(8))
                .SetBorder(Border.NO_BORDER);

            headerTable.AddCell(infoCell);

            // Añadir la tabla del encabezado al documento
            document.Add(headerTable);

            // Línea separadora
            document.Add(new Paragraph("\n"));
        }




        private void AddCompraContent(Document document, Vencordencompra compra, DeviceRgb color)
        {
            // Definir la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 3, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Primera fila de la tabla (Encabezados)
            table.AddHeaderCell(new Cell().Add(new Paragraph("USO DE CFDI").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MÉTODO DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONDICIONES DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FORMA DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TIPO DE CAMBIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Segunda fila con los valores de la requisición
            table.AddCell(new Cell().Add(new Paragraph(compra.UsoCFDI).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(compra.MetodoPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(compra.CondicionesPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(compra.FormaPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(compra.TipoCambio.ToString()).SetFont(font).SetFontSize(fontSize7)));

            // Añadir la tabla al documento
            document.Add(table);
        }



        private void AddDetallesCompraContent(Document document, List<vdetordencompra> detcompraList, DeviceRgb color)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1, 1, 1, 1, 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar encabezados
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONCEPTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CANTIDAD").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PRECIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE IVA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE TOTAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            foreach (var detcompra in detcompraList)
            {
                table.AddCell(new Cell().Add(new Paragraph(detcompra.Concepto.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detcompra.Nota).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detcompra.Cantidad.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detcompra.Costo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detcompra.Importe.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detcompra.ImporteIVA.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detcompra.ImporteTotal.ToString()).SetFont(font).SetFontSize(fontSize7)));

            }
            // Añadir la tabla al documento
            document.Add(table);

        }


        private void AddTotalesContent(Document document, Vencordencompra compra)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;

            // Espacio para evitar superposición con el contenido anterior
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Párrafo para el Subtotal
            Paragraph subtotalParagraph = new Paragraph("Subtotal: " + compra.Subtotal.ToString("C")).SetFont(font).SetFontSize(fontSize9)
                .SetTextAlignment(TextAlignment.RIGHT) // Alineado a la derecha
                .SetBold();
            document.Add(subtotalParagraph);


            Paragraph ivaParagraph = new Paragraph("IVA: " + compra.IVA.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(ivaParagraph);


            Paragraph totalParagraph = new Paragraph("Total: " + compra.Total.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(totalParagraph);

            // Espacio adicional al final
            document.Add(new Paragraph("\n").SetFontSize(12));
        }






        private void AddEncabezadoRecepContent(Document document, vencrecepcion recepcion)
        {
            // Crear una tabla para el encabezado
            Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2 })).UseAllAvailableWidth();

            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Celda para la información de la recepcion
            Cell infoCell = new Cell()
                .Add(new Paragraph("RECEPCIOÓN NÚM: " + recepcion.idrecepcion).SetFontSize(12).SetBold())
                .Add(new Paragraph("Fecha: " + recepcion.Fecha.ToShortDateString()).SetFontSize(10))
                .Add(new Paragraph("PROVEEDOR: " + recepcion.Proveedor).SetFontSize(10).SetBold())
                .SetBorder(Border.NO_BORDER);

            headerTable.AddCell(infoCell);

            // Añadir la tabla del encabezado al documento
            document.Add(headerTable);

            // Línea separadora
            document.Add(new Paragraph("\n"));
        }





        private void AddRecepcionContent(Document document, vencrecepcion recepcion, DeviceRgb color)
        {
            // Definir la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 3, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Primera fila de la tabla (Encabezados)
            table.AddHeaderCell(new Cell().Add(new Paragraph("USO DE CFDI").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MÉTODO DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONDICIONES DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FORMA DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Segunda fila con los valores de la recepcion
            table.AddCell(new Cell().Add(new Paragraph(recepcion.UsoCFDI).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(recepcion.MetodoPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(recepcion.CondicionesPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(recepcion.FormaPago).SetFont(font).SetFontSize(fontSize7)));

            // Añadir la tabla al documento
            document.Add(table);
        }





        private void AddDetallesRecepcionContent(Document document, List<vdetrecepcion> detrecepList, DeviceRgb color)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1, 1, 1, 1, 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar encabezados
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONCEPTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CANTIDAD").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PRECIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE IVA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE TOTAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            foreach (var detrecep in detrecepList)
            {
                table.AddCell(new Cell().Add(new Paragraph(detrecep.Concepto.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrecep.nota).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrecep.cantidad.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrecep.costo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrecep.importe.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrecep.importeiva.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detrecep.importetotal.ToString()).SetFont(font).SetFontSize(fontSize7)));

            }
            // Añadir la tabla al documento
            document.Add(table);

        }



        private void AddTotalesContent(Document document, vencrecepcion recepcion)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;

            // Espacio para evitar superposición con el contenido anterior
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Párrafo para el Subtotal
            Paragraph subtotalParagraph = new Paragraph("Subtotal: " + recepcion.Subtotal.ToString("C")).SetFont(font).SetFontSize(fontSize9)
                .SetTextAlignment(TextAlignment.RIGHT) // Alineado a la derecha
                .SetBold();
            document.Add(subtotalParagraph);


            Paragraph ivaParagraph = new Paragraph("IVA: " + recepcion.IVA.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(ivaParagraph);


            Paragraph totalParagraph = new Paragraph("Total: " + recepcion.Total.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(totalParagraph);

            // Espacio adicional al final
            document.Add(new Paragraph("\n").SetFontSize(12));
        }









        private void AddEncabezadoDevolucionContent(Document document, vencdevolucion devolucion)
        {
            // Crear una tabla para el encabezado
            Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2 })).UseAllAvailableWidth();

            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Espacio para evitar superposición
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));
            document.Add(new Paragraph("\n").SetFontSize(12));


            // Celda para la información de la devolucion
            Cell infoCell = new Cell()
                .Add(new Paragraph("DEVOLUCIÓN NÚM: " + devolucion.iddevolucion).SetFontSize(12).SetBold())
                .Add(new Paragraph("Fecha: " + devolucion.Fecha.ToShortDateString()).SetFontSize(10))
                .Add(new Paragraph("PROVEEDOR: " + devolucion.Proveedor).SetFontSize(10).SetBold())
                .SetBorder(Border.NO_BORDER);

            headerTable.AddCell(infoCell);

            // Añadir la tabla del encabezado al documento
            document.Add(headerTable);

            // Línea separadora
            document.Add(new Paragraph("\n"));
        }





        private void AddDevoluciónContent(Document document, vencdevolucion devolucion, DeviceRgb color)
        {
            // Definir la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 2, 3, 2, 2 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);


            // Primera fila de la tabla (Encabezados)
            table.AddHeaderCell(new Cell().Add(new Paragraph("USO DE CFDI").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("MÉTODO DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONDICIONES DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("FORMA DE PAGO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Segunda fila con los valores de la recepcion
            table.AddCell(new Cell().Add(new Paragraph(devolucion.UsoCFDI).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(devolucion.MetodoPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(devolucion.CondicionesPago).SetFont(font).SetFontSize(fontSize7)));
            table.AddCell(new Cell().Add(new Paragraph(devolucion.FormaPago).SetFont(font).SetFontSize(fontSize7)));

            // Añadir la tabla al documento
            document.Add(table);
        }





        private void AddDetallesDevolucionContent(Document document, List<vdetdevolucion> detdevoList, DeviceRgb color)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;
            float fontSize7 = 7;

            // Crear una tabla con las columnas necesarias
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1, 1, 1, 1, 1 })).UseAllAvailableWidth();
            // Encabezados
            Cell headerCell = new Cell().SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetTextAlignment(TextAlignment.CENTER)
                                        .SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

            // Agregar encabezados
            table.AddHeaderCell(new Cell().Add(new Paragraph("CONCEPTO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("NOTA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("CANTIDAD").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("PRECIO").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE IVA").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("IMPORTE TOTAL").SetFont(font).SetFontSize(fontSize9).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            foreach (var detdevo in detdevoList)
            {
                table.AddCell(new Cell().Add(new Paragraph(detdevo.Concepto.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detdevo.nota).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detdevo.cantidad.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detdevo.costo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detdevo.importe.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detdevo.importeiva.ToString()).SetFont(font).SetFontSize(fontSize7)));
                table.AddCell(new Cell().Add(new Paragraph(detdevo.importetotal.ToString()).SetFont(font).SetFontSize(fontSize7)));

            }
            // Añadir la tabla al documento
            document.Add(table);

        }



        private void AddTotalesDevolucionContent(Document document, vencdevolucion devolucion)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize9 = 9;

            // Espacio para evitar superposición con el contenido anterior
            document.Add(new Paragraph("\n").SetFontSize(12));

            // Párrafo para el Subtotal
            Paragraph subtotalParagraph = new Paragraph("Subtotal: " + devolucion.Subtotal.ToString("C")).SetFont(font).SetFontSize(fontSize9)
                .SetTextAlignment(TextAlignment.RIGHT) // Alineado a la derecha
                .SetBold();
            document.Add(subtotalParagraph);


            Paragraph ivaParagraph = new Paragraph("IVA: " + devolucion.IVA.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(ivaParagraph);


            Paragraph totalParagraph = new Paragraph("Total: " + devolucion.Total.ToString("C")).SetFont(font).SetFontSize(fontSize9).SetTextAlignment(TextAlignment.RIGHT).SetBold();
            document.Add(totalParagraph);

            // Espacio adicional al final
            document.Add(new Paragraph("\n").SetFontSize(12));
        }



    }


}
