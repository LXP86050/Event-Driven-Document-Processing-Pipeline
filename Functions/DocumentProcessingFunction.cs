using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using DocumentProcessor.Services;
using DocumentProcessor.Data;
using DocumentProcessor.Models;

namespace DocumentProcessor.Functions;

public class DocumentProcessingFunction
{
    private readonly ILogger<DocumentProcessingFunction> _logger;
    private readonly IPdfExtractionService _pdfExtractor;
    private readonly IOpenAIService _openAiService;
    private readonly DocumentDbContext _dbContext;

    public DocumentProcessingFunction(
        ILogger<DocumentProcessingFunction> logger,
        IPdfExtractionService pdfExtractor,
        IOpenAIService openAiService,
        DocumentDbContext dbContext)
    {
        _logger = logger;
        _pdfExtractor = pdfExtractor;
        _openAiService = openAiService;
        _dbContext = dbContext;
    }

    [Function(nameof(DocumentProcessingFunction))]
    public async Task Run(
        [ServiceBusTrigger("document-jobs", Connection = "ServiceBusConnection")] string message,
        [BlobInput("documents/{message}", Connection = "AzureWebJobsStorage")] Stream blobStream)
    {
        _logger.LogInformation("Processing document triggered for blob: {BlobName}", message);

        if (blobStream == null || blobStream.Length == 0)
        {
            _logger.LogError("Blob stream is empty or null for {BlobName}", message);
            return;
        }

        try
        {
            // 1. Extract raw text from PDF
            _logger.LogInformation("Extracting text from PDF {BlobName}", message);
            var extractedText = await _pdfExtractor.ExtractTextAsync(blobStream);
            
            // Limit text size to avoid exceeding LLM context windows
            if (extractedText.Length > 20000)
            {
                extractedText = extractedText.Substring(0, 20000); // Take first 20k chars
                _logger.LogWarning("Text truncated to 20k characters for {BlobName}", message);
            }

            // 2. Extract structured insights using Azure OpenAI
            _logger.LogInformation("Sending text to Azure OpenAI for {BlobName}", message);
            var insights = await _openAiService.ExtractInsightsAsync(extractedText);

            // 3. Save to PostgreSQL Database
            _logger.LogInformation("Saving insights to PostgreSQL for {BlobName}", message);
            var processedDocument = new ProcessedDocument
            {
                FileName = message,
                DocumentType = insights.DocumentType,
                Summary = insights.Summary,
                ExtractedEntities = insights.ExtractedEntitiesJson,
                UploadedAt = DateTimeOffset.UtcNow // In a real scenario, get from blob metadata
            };

            _dbContext.ProcessedDocuments.Add(processedDocument);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Successfully processed and stored document: {BlobName}", message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process document {BlobName}", message);
            throw; // Re-throw to allow Service Bus to dead-letter the message eventually
        }
    }
}
