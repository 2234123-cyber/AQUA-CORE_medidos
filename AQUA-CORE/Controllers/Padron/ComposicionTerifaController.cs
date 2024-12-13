using System.IO;
using Microsoft.AspNetCore.Mvc;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Geom;

public class ComposicionTerifaController : Controller
{
    public IActionResult GenerarPDF()
    {
        var data = GetDataForPdf(); // Método para obtener los datos necesarios para el PDF

        using (MemoryStream ms = new MemoryStream())
        {
            // Inicializa el escritor de PDF y el documento
            PdfWriter writer = new PdfWriter(ms);
            PdfDocument pdf = new PdfDocument(writer);
            Document document = new Document(pdf, PageSize.A4);
            document.SetMargins(20, 20, 20, 20);

            // Título del documento
            document.Add(new Paragraph("Composición de Padrón por Tarifa").SetFontSize(16).SetBold());
            document.Add(new Paragraph(" ").SetFontSize(8)); // Espacio

            // Crear una tabla
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 3, 2 })).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("Tarifa").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cuantos").SetBold()));

            // Llenar la tabla con datos
            foreach (var item in data)
            {
                table.AddCell(new Cell().Add(new Paragraph(item.Tarifa)));
                table.AddCell(new Cell().Add(new Paragraph(item.Cuantos.ToString())));
            }

            // Agregar la tabla al documento
            document.Add(table);

            // Cerrar el documento
            document.Close();

            // Retornar el archivo PDF
            return File(ms.ToArray(), "application/pdf", "ComposicionPorTarifa.pdf");
        }
    }

    private IEnumerable<ComposicionTarifa> GetDataForPdf()
    {
        // Simula datos o reemplázalos con tu consulta a la base de datos
        return new List<ComposicionTarifa>
        {
            new ComposicionTarifa { Tarifa = "Residencial", Cuantos = 150 },
            new ComposicionTarifa { Tarifa = "Comercial", Cuantos = 200 },
        };
    }
}

public class ComposicionTarifa
{
    public string Tarifa { get; set; }
    public int Cuantos { get; set; }
}
