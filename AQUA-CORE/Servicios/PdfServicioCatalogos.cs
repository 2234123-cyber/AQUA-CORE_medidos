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

                // Agregar tabla que añade el logo al documento
                AgregarLogoAsync(document);



                // Agregar métodos para agregar las tablas de cada catálogo según la lista genérica que recibe el método CreatePdfAsync

                switch (typeof(T).Name)
                {
                    case nameof(Algoritmos):
                        AddAlgoritmosContent(document, data.Cast<Algoritmos>().ToList());
                        break;


                    default:
                        throw new ArgumentException("Tipo de datos no soportado");
                }

                document.Close();
                return ms.ToArray();
            }
        }

        private async Task AgregarLogoAsync(Document document)
        {
            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync();

            if (datosEmpresa.Logo_Empresa == null || datosEmpresa.Logo_Empresa.Length == 0)
            {
                // Si el logo no se carga correctamente
                return;
            }

            // Cargar la imagen desde el repositorio centralizado de los datos de la empresa
            ImageData imageData = ImageDataFactory.Create(datosEmpresa.Logo_Empresa);
            Image imagen = new Image(imageData);

            // Ajustar la imagen
            imagen.ScaleToFit(140, 100);
            imagen.SetFixedPosition(1, 10, 690);

            // Agregar la imagen al documento
            document.Add(imagen);
        }


        private void AddAlgortimosContent(Document document, Algoritmos objAlgoritmo)
        {

            document.Add(new Paragraph($"Clave: {objAlgoritmo.clave}"));
            document.Add(new Paragraph($"Dirección: {objAlgoritmo.Descripcion}"));

        }

        private void AddAlgoritmosContent(Document document, List<Algoritmos> algoritmosList)
        {
            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize = 12;

            // Crear una tabla con tres columnas
            // Tabla de tres columnas: columnas; (1/10 * 100) = 10% | (3/10 * 100) = 30% | (2/10 * 100) = 20% | 60% == 100% del ancho de la tabla en este ejemplo, es relativo
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            table.AddHeaderCell(new Cell().Add(new Paragraph("Clave").SetFont(font).SetFontSize(fontSize).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Descripción").SetFont(font).SetFontSize(fontSize).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Acción").SetFont(font).SetFontSize(fontSize).SetBold().SetFontColor(new DeviceRgb(255, 255, 255))).SetBackgroundColor(new DeviceRgb(132, 25, 2)).SetBorder(Border.NO_BORDER));

            // Añadir las filas con los datos de la lista
            foreach (var algoritmo in algoritmosList)
            {
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.clave.ToString()).SetFont(font).SetFontSize(fontSize)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.Descripcion).SetFont(font).SetFontSize(fontSize)).SetBorder(Border.NO_BORDER));
                table.AddCell(new Cell().Add(new Paragraph(algoritmo.Accion).SetFont(font).SetFontSize(fontSize)).SetBorder(Border.NO_BORDER));
            }


            // Se crea un contenedor al que se agrega la tabka y despues se agrega el contenedor al documento
            Div div = new Div().Add(table);
            div.SetFixedPosition(20, 590, 580); // X, Y, Width (ajustar según sea necesario)

            document.Add(div);

        }

    }
}
