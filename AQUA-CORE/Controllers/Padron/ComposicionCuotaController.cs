using System.IO;
using Microsoft.AspNetCore.Mvc;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Geom;
using System.Collections.Generic;
using System.Threading.Tasks;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using SIAAPI.Reportes;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models;

public class ComposicionCuotaController : Controller
{
    private readonly IRespositorioDatosEmpresa _repositorioempresa; // Suponiendo que tienes un repositorio para los datos de la empresa.
    private readonly IRespositorioDatosEmpresa _datosEmpresaService; // Servicio para los datos de la empresa
    private readonly IRepositorioComposicion _composicionCuotaService; // Servicio que obtiene los datos reales de las composiciones de cuota

    public ComposicionCuotaController(IRespositorioDatosEmpresa repositorioempresa, IRespositorioDatosEmpresa datosEmpresaService, IRepositorioComposicion composicionCuotaService)
    {
        _repositorioempresa = repositorioempresa;
        _datosEmpresaService = datosEmpresaService;
        _composicionCuotaService = composicionCuotaService;
    }

    public async Task<IActionResult> GenerarPDF()
    {
        // Obtener los datos reales de las composiciones de cuota usando el servicio `ObtenerTODO`
        var cuota = "tuParametroCuota"; // Asegúrate de obtener o definir el parámetro para la cuota correctamente
        var data = await _composicionCuotaService.ObtenerTODO(cuota); // Llamada al método para obtener las composiciones de cuota

        var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1); // Obtén los datos de la empresa

        using (MemoryStream ms = new MemoryStream())
        {
            // Inicializa el escritor de PDF y el documento
            PdfWriter writer = new PdfWriter(ms);
            PdfDocument pdf = new PdfDocument(writer);
            Document document = new Document(pdf, PageSize.A4);
            document.SetMargins(20, 20, 20, 20);

            // Agregar logo y encabezado de la empresa
            await AgregarLogoAsync(document);
            await AddEncabezadoEmpresaContent(document);

            // Título del documento
            AddTituloContent(document, "Lista de Composiciones por Cuota");

            document.Add(new Paragraph(" ").SetFontSize(8)); // Espacio

            // Crear una tabla
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 4, 2 })).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("#").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Colonia").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetBold()));

            // Llenar la tabla con datos reales
            foreach (var item in data)
            {
                table.AddCell(new Cell().Add(new Paragraph(item.CUOTA))); // Ajustar según la propiedad del modelo
                table.AddCell(new Cell().Add(new Paragraph(item.Descripcion))); // Ajustar según la propiedad del modelo
                table.AddCell(new Cell().Add(new Paragraph(item.cuantos.ToString("")))); // Ajustar según la propiedad del modelo
            }

            // Agregar la tabla al documento
            document.Add(table);

            // Cerrar el documento
            document.Close();

            // Retornar el archivo PDF
            return File(ms.ToArray(), "application/pdf", "ComposicionesPorCuota.pdf");
        }
    }

    // Método que obtiene los datos reales de las composiciones de cuota desde un servicio o repositorio
    private async Task<IEnumerable<composicioncuota>> GetDataForPdf(string cuota)
    {
        // Llamada al servicio que devuelve los datos reales de las composiciones de cuota
        return await _composicionCuotaService.ObtenerTODO(cuota); // Método que consulta los datos reales de composicioncuota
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
        imagen.ScaleToFit(100, 70);
        imagen.SetFixedPosition(1, 20, 720);

        // Agregar la imagen al documento
        ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
        document.Add(imagen);
        int r = color.Red;
        int g = color.Green;
        int b = color.Blue;
        // Se debe crear una propiedad de color o se puede usar directamente DeviceRgb(r, g, b)
    }

    private async Task AddEncabezadoEmpresaContent(Document document)
    {
        var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

        PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        float fontSize12 = 10;
        float fontSize10 = 10;
        float fontSize8 = 10;

        // Crear una tabla con una columna
        Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

        // Agregar los encabezados de esta tabla en particular
        Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER));
        tableEncabezado.AddHeaderCell(cell);

        Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER));
        tableEncabezado.AddHeaderCell(cell2);

        Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER));
        tableEncabezado.AddHeaderCell(cell3);

        document.Add(tableEncabezado);
    }

    private void AddTituloContent(Document document, string tituloReporte)
    {
        PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        float fontSize12 = 9;
        float fontSize10 = 9;
        float fontSize8 = 9;

        // Crear una tabla con una columna
        Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();

        // Agregar los encabezados de esta tabla en particular
        Cell cell = new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)); // Centrando el texto
        tableTitulo.AddHeaderCell(cell);

        Cell cell2 = new Cell().Add(new Paragraph(tituloReporte).SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)); // Centrando el texto
        tableTitulo.AddHeaderCell(cell2);

        string fechaActual = DateTime.Now.ToLongDateString();

        Cell cell3 = new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.LEFT)); // Centrando el texto
        cell3.SetHorizontalAlignment(HorizontalAlignment.LEFT);
        tableTitulo.AddHeaderCell(cell3);

        tableTitulo.SetPaddingBottom(10);

        document.Add(tableTitulo);
    }
}
