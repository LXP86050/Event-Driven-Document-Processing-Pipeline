using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using System.Text;

namespace DocumentProcessor.Services;

public class PdfExtractionService : IPdfExtractionService
{
    public Task<string> ExtractTextAsync(Stream pdfStream)
    {
        var sb = new StringBuilder();

        using (var reader = new PdfReader(pdfStream))
        using (var document = new PdfDocument(reader))
        {
            for (int i = 1; i <= document.GetNumberOfPages(); i++)
            {
                var text = PdfTextExtractor.GetTextFromPage(document.GetPage(i));
                sb.AppendLine(text);
            }
        }

        return Task.FromResult(sb.ToString());
    }
}
