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
public class ComposicionGiroController : Controller
{
    private readonly IRespositorioDatosEmpresa _repositorioempresa;
    private readonly IRespositorioDatosEmpresa _datosEmpresaService;
    private readonly IRepositorioComposicion _composicionGiro;

    public ComposicionGiroController(IRespositorioDatosEmpresa repositorioempresa, IRespositorioDatosEmpresa datosEmpresaService, IRepositorioComposicion composicionGiro)
    {
        _repositorioempresa = repositorioempresa;
        _datosEmpresaService = datosEmpresaService;
        _composicionGiro= composicionGiro;
    }
    public async Task<IActionResult> GenerarPDF()
    {
        var Giro = "tuParametroGiro";
        var data = await _composicionGiro.ObtenerTodosGiros();

        var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

        using (MemoryStream ms = new MemoryStream())
        {
            PdfWriter writer = new PdfWriter(ms);
            PdfDocument pdf = new PdfDocument(writer);
            Document document = new Document(pdf, PageSize.A4);
            document.SetMargins(20, 20, 20, 20);

            await AgregarLogoAsync(document);
            await AddEncabezadoEmpresaContent(document);

            AddTituloContent(document, "Lista de Composiciones por Giro");

            document.Add(new Paragraph(" ").SetFontSize(8));

            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 4, 2 })).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("#").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Giros").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetBold()));

            long sumatotal = 0;

            foreach (var item in data)
            {
                table.AddCell(new Cell().Add(new Paragraph(item.IDGiro.ToString(""))));
                table.AddCell(new Cell().Add(new Paragraph(item.Giro)));
                table.AddCell(new Cell().Add(new Paragraph(item.Cuantos.ToString(""))));
                sumatotal += item.Cuantos;
            }

            // Agregar fila de Total General
            table.AddCell(new Cell(1, 2).Add(new Paragraph("Total General").SetBold())); // Celda combinada de 2 columnas
            table.AddCell(new Cell().Add(new Paragraph(sumatotal.ToString()).SetBold()));


            document.Add(table);
            document.Close();

            return File(ms.ToArray(), "application/pdf", "ComposicionesPorGiro.pdf");
        }
    }

    private async Task<IEnumerable<composiciongiro>> GetDataForPdf()
    {
        return await _composicionGiro.ObtenerTodosGiros();
    }

    private async Task AgregarLogoAsync(Document document)
    {
        var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

        if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
        {
            return;
        }

        ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
        Image imagen = new Image(imageData);

        imagen.ScaleToFit(60, 70);
        imagen.SetFixedPosition(20, 780);

        ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
        document.Add(imagen);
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

    public class ComposicionGiro
{
    public int IDGiro { get; set; }
    public string Giro { get; set; }
    public int Cuantos { get; set; }
}
}

