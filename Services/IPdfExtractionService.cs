namespace DocumentProcessor.Services;

public interface IPdfExtractionService
{
    Task<string> ExtractTextAsync(Stream pdfStream);
}
