/*using System.IO;
using Microsoft.AspNetCore.Mvc;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Geom;

public class ComposicionColoniaController : Controller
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
            document.Add(new Paragraph("Lista de Composiciones por Colonia").SetFontSize(16).SetBold());
            document.Add(new Paragraph(" ").SetFontSize(8)); // Espacio

            // Crear una tabla
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 2 })).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("#").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Colonia").SetBold()));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Total").SetBold()));

            // Llenar la tabla con datos
            foreach (var item in data)
            {
                table.AddCell(new Cell().Add(new Paragraph(item.IDColonia.ToString())));
                table.AddCell(new Cell().Add(new Paragraph(item.Colonia)));
                table.AddCell(new Cell().Add(new Paragraph(item.Colonia.ToString())));
            }

            // Agregar la tabla al documento
            document.Add(table);

            // Cerrar el documento
            document.Close();

            // Retornar el archivo PDF
            return File(ms.ToArray(), "application/pdf", "ComposicionPorColonia.pdf");
        }
    }

    private IEnumerable<ComposicionColonia> GetDataForPdf()
    {
        // Simula datos o reemplázalos con tu consulta a la base de datos
        return new List<ComposicionColonia>
        {
            new ComposicionColonia { IDColonia = 1, Colonia = "Colonia A", Cuantos = 150 },
            new ComposicionColonia { IDColonia = 2, Colonia = "Colonia B", Cuantos = 200 },
        };
    }
}

public class ComposicionColonia
{
    public int IDColonia { get; set; }
    public string Colonia { get; set; }
    public int Cuantos { get; set; }
}
*/