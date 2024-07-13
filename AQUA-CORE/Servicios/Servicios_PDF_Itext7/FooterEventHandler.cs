using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout;
using iText.Layout.Properties;
using iText.Kernel.Events;
using iText.Kernel.Font;

namespace AQUA_CORE.Servicios.Servicios_PDF_Itext7
{
    public class FooterEventHandler : IEventHandler
    {

        private Document _document;
        private PdfFont _font;
        private float _fontSize;

        public FooterEventHandler(Document document, PdfFont font, float fontSize)
        {
            _document = document;
            _font = font;
            _fontSize = fontSize;
        }

        public void HandleEvent(Event @event)
        {
            PdfDocumentEvent docEvent = (PdfDocumentEvent)@event;
            PdfDocument pdfDoc = docEvent.GetDocument();
            PdfPage page = docEvent.GetPage();
            int pageNumber = pdfDoc.GetPageNumber(page);

            // Crear el canvas para dibujar en la página
            PdfCanvas canvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), pdfDoc);

            // Obtener el ancho y alto de la página
            float x = pdfDoc.GetDefaultPageSize().GetWidth() / 2;
            float y = 30; // Posición Y para el pie de página

            // Agregar el número de página
            canvas.BeginText()
                  .SetFontAndSize(_font, _fontSize)
                  .MoveText(x, y)
                  .ShowText("Página " + pageNumber)
                  .EndText();

            // Dibujar una línea encima del pie de página
            canvas.SetStrokeColorGray(0.8f)
                  .SetLineWidth(0.5f)
                  .MoveTo(x - 297.5f, y + 10)
                  .LineTo(x + 297.5f, y + 10)
                  .Stroke();
        }
    }
}
