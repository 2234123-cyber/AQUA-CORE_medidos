using System.IO;
using Microsoft.AspNetCore.Mvc;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Geom;

public class ComposicionGiroController : Controller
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
            document.Add(new Paragraph("Listado de Composición por Giros").SetFontSize(16).SetBold());
            document.Add(new Paragraph(" ").SetFontSize(8)); // Espacio

            // Crear una tabla
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 4, 2 })).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("#").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Giro").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cuantos").SetBold()));

            // Llenar la tabla con datos
            foreach (var item in data)
            {
                table.AddCell(new Cell().Add(new Paragraph(item.IDGiro.ToString())));
                table.AddCell(new Cell().Add(new Paragraph(item.Giro)));
                table.AddCell(new Cell().Add(new Paragraph(item.Cuantos.ToString())));
            }

            // Agregar la tabla al documento
            document.Add(table);

            // Cerrar el documento
            document.Close();

            // Retornar el archivo PDF
            return File(ms.ToArray(), "application/pdf", "ComposicionesPorGiro.pdf");
        }
    }

    private IEnumerable<ComposicionGiro> GetDataForPdf()
    {
        // Simula datos o reemplázalos con tu consulta a la base de datos
        return new List<ComposicionGiro>
        {
            new ComposicionGiro { IDGiro = 1, Giro = "Giro A", Cuantos = 100 },
            new ComposicionGiro { IDGiro = 2, Giro = "Giro B", Cuantos = 200 },
        };
    }
}

public class ComposicionGiro
{
    public int IDGiro { get; set; }
    public string Giro { get; set; }
    public int Cuantos { get; set; }
}
