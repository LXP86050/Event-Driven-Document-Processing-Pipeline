using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using DocumentProcessor.Data;
using DocumentProcessor.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // Setup DbContext
        var connectionString = context.Configuration["PostgresConnection"] 
                               ?? throw new InvalidOperationException("PostgresConnection missing.");
        services.AddDbContext<DocumentDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Setup AI Service & PDF Service
        services.AddScoped<IOpenAIService, OpenAIService>();
        services.AddScoped<IPdfExtractionService, PdfExtractionService>();
    })
    .Build();

host.Run();
