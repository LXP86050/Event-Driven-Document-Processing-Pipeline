using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace DocumentProcessor.Functions;

public class BlobIngestionFunction
{
    private readonly ILogger<BlobIngestionFunction> _logger;

    public BlobIngestionFunction(ILogger<BlobIngestionFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(BlobIngestionFunction))]
    [ServiceBusOutput("document-jobs", Connection = "ServiceBusConnection")]
    public string Run(
        [BlobTrigger("documents/{name}", Connection = "AzureWebJobsStorage")] Stream stream,
        string name)
    {
        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {Name} \n Size: {Length} Bytes", name, stream.Length);

        // In a real scenario, we might want to store the full path, metadata, correlation ID.
        // For simplicity, we just pass the blob name downstream as a message payload.
        // The processing function will download it using the Azure Blob SDK.
        return name;
    }
}
