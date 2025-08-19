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
using AQUA_CORE.Models.Padron;

public class ComposicionDiametroController : Controller
{
    private readonly IRespositorioDatosEmpresa _repositorioempresa; 
    private readonly IRespositorioDatosEmpresa _datosEmpresaService; 
    private readonly IRepositorioComposicion _composicionCuotaService; 

    public ComposicionDiametroController(IRespositorioDatosEmpresa repositorioempresa, IRespositorioDatosEmpresa datosEmpresaService, IRepositorioComposicion composicionCuotaService)
    {
        _repositorioempresa = repositorioempresa;
        _datosEmpresaService = datosEmpresaService;
        _composicionCuotaService = composicionCuotaService;
    }

    public async Task<IActionResult> GenerarPDF()
    {
        // Obtener los datos reales de las composiciones de cuota usando el servicio `ObtenerTODO`
        
        var data = await _composicionCuotaService.ListadoXDiametro(); // Llamada al método para obtener las composiciones de cuota

        var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1); // Obtén los datos de la empresa

        using (MemoryStream ms = new MemoryStream())
        {
            PdfWriter writer = new PdfWriter(ms);
            PdfDocument pdf = new PdfDocument(writer);
            Document document = new Document(pdf, PageSize.A4);
            document.SetMargins(20, 20, 20, 20);

            await AgregarLogoAsync(document);
            await AddEncabezadoEmpresaContent(document);

            AddTituloContent(document, "Lista de Composiciones por Cuota");

            document.Add(new Paragraph(" ").SetFontSize(8));
            // Crear una tabla
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 4, 2 })).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("Diametro").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cuantos").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetBold()));

            long sumatotal = 0;


            // Llenar la tabla con datos reales
            foreach (var item in data)
            {
                table.AddCell(new Cell().Add(new Paragraph(item.ID_Diametro.ToString("")))); 
                table.AddCell(new Cell().Add(new Paragraph(item.Diametro)));
                table.AddCell(new Cell().Add(new Paragraph(item.Cuantos.ToString(""))));

                sumatotal += item.Cuantos;
            }

            // Agregar fila de Total General
            table.AddCell(new Cell(1, 2).Add(new Paragraph("Total General").SetBold())); // Celda combinada de 2 columnas
            table.AddCell(new Cell().Add(new Paragraph(sumatotal.ToString()).SetBold()));

            // Agregar la tabla al documento
            document.Add(table);

            // Cerrar el documento
            document.Close();

            // Retornar el archivo PDF
            return File(ms.ToArray(), "application/pdf", "ComposicionesPordiametro.pdf");
        }
    }

    // Método que obtiene los datos reales de las composiciones de cuota desde un servicio o repositorio
    private async Task<IEnumerable<composiciondiametro>> GetDataForPdf()
    {
       
        return await _composicionCuotaService.ListadoXDiametro(); // Método que consulta los datos reales de composicioncuota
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
        imagen.ScaleToFit(55, 70); // Escala el logo
        imagen.SetFixedPosition(20, 780); // Establecer la posición en la esquina superior izquierda

        // Agregar la imagen al documento
        ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
        document.Add(imagen);

        int r = color.Red;
        int g = color.Green;
        int b = color.Blue;
        // Aquí puedes usar el color si es necesario más adelante
    }
    private async Task AddEncabezadoEmpresaContent(Document document)
    {
        var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

        PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        float fontSize12 = 10;

        Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

        Cell cell = new Cell().Add(new Paragraph(""))
                            .SetFont(font)
                            .SetFontSize(fontSize12)
                            .SetTextAlignment(TextAlignment.CENTER);

        tableEncabezado.AddCell(cell);

        document.Add(tableEncabezado);
    }

    private void AddTituloContent(Document document, string tituloReporte)
    {
        PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        float fontSize12 = 9;
        float fontSize10 = 9;
        float fontSize8 = 9;

        Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();

        Cell cell = new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER));
        tableTitulo.AddHeaderCell(cell);

        Cell cell2 = new Cell().Add(new Paragraph(tituloReporte).SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER));
        tableTitulo.AddHeaderCell(cell2);

        string fechaActual = DateTime.Now.ToLongDateString();

        Cell cell3 = new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.LEFT));
        cell3.SetHorizontalAlignment(HorizontalAlignment.LEFT);
        tableTitulo.AddHeaderCell(cell3);

        tableTitulo.SetPaddingBottom(10);

        document.Add(tableTitulo);
    }
}
