using System.ClientModel;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace DocumentProcessor.Services;

public class OpenAIService : IOpenAIService
{
    private readonly string _endpoint;
    private readonly string _apiKey;
    private readonly string _modelName;
    private readonly ChatClient? _chatClient;

    public OpenAIService(IConfiguration configuration)
    {
        _endpoint = configuration["OpenAIEndpoint"] ?? "";
        _apiKey = configuration["OpenAIApiKey"] ?? "";
        _modelName = configuration["OpenAIModelName"] ?? "gpt-4o-mini";

        if (!string.IsNullOrEmpty(_endpoint) && !string.IsNullOrEmpty(_apiKey) && _apiKey != "YOUR_OPENAI_API_KEY")
        {
            var azureClient = new AzureOpenAIClient(new Uri(_endpoint), new ApiKeyCredential(_apiKey));
            _chatClient = azureClient.GetChatClient(_modelName);
        }
    }

    public async Task<DocumentInsight> ExtractInsightsAsync(string text)
    {
        if (_chatClient == null)
        {
            // Return mock data if OpenAI is not configured
            return new DocumentInsight(
                "Mock Invoice", 
                "This is a mock summary because OpenAI keys are missing.", 
                "{\"CustomerName\": \"Mock Corp\", \"TotalAmount\": \"$100.00\"}");
        }

        var systemPrompt = @"You are a document extraction assistant.
Analyze the provided text and strictly output ONLY a JSON object with the following schema:
{
    ""DocumentType"": ""string (e.g., Invoice, Resume, Contract, etc.)"",
    ""Summary"": ""string (a brief 1-2 sentence summary of the document)"",
    ""Entities"": { ... key-value pairs of any relevant extracted entities ... }
}";

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(text)
        };

        var options = new ChatCompletionOptions
        {
            Temperature = 0.1f,
            ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
        };

        var response = await _chatClient.CompleteChatAsync(messages, options);
        var responseText = response.Value.Content[0].Text;

        try
        {
            using var doc = JsonDocument.Parse(responseText);
            var root = doc.RootElement;
            
            var type = root.TryGetProperty("DocumentType", out var typeEl) ? typeEl.GetString() ?? "Unknown" : "Unknown";
            var summary = root.TryGetProperty("Summary", out var sumEl) ? sumEl.GetString() ?? "" : "";
            var entities = root.TryGetProperty("Entities", out var entEl) ? entEl.GetRawText() : "{}";

            return new DocumentInsight(type, summary, entities);
        }
        catch (JsonException)
        {
            // Fallback in case of parsing error
            return new DocumentInsight("Unknown", "Failed to parse AI response", "{}");
        }
    }
}
