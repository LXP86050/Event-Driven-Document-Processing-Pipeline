namespace DocumentProcessor.Services;

public record DocumentInsight(string DocumentType, string Summary, string ExtractedEntitiesJson);

public interface IOpenAIService
{
    Task<DocumentInsight> ExtractInsightsAsync(string text);
}
