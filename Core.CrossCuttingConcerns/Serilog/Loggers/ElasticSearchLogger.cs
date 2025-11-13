using Core.CrossCuttingConcerns.Serilog.ConfigurationModels;
using Core.CrossCuttingConcerns.Serilog.Messages;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Elasticsearch;
using Elasticsearch.Net;

namespace Core.CrossCuttingConcerns.Serilog.Loggers;

public class ElasticSearchLogger : LoggerServiceBase
{
    public ElasticSearchLogger(IConfiguration configuration)
    {
        ElasticsearchLogConfiguration logConfiguration = configuration.GetSection("SerilogConfigurations:ElasticSearchLogConfiguration").Get<ElasticsearchLogConfiguration>() ?? throw new Exception(SeriLogMessages.NullOptionsMessage);

        ElasticsearchSinkOptions sinkOptions = new ElasticsearchSinkOptions(new Uri(logConfiguration.Url))
        {
            IndexFormat = $"{logConfiguration.IndexFormat}-{DateTime.UtcNow:yyyy.MM.dd}",
            AutoRegisterTemplate = logConfiguration.AutoRegisterTemplate,
            OverwriteTemplate = logConfiguration.OverwriteTemplate,
            NumberOfShards = logConfiguration.NumberOfShards,
            NumberOfReplicas = logConfiguration.NumberOfReplicas,
            EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog,
            ModifyConnectionSettings = c => c.ApiKeyAuthentication(new ApiKeyAuthenticationCredentials(logConfiguration.EncodedKey))
        };

        LogEventLevel level = Enum.Parse<LogEventLevel>(logConfiguration.MinimumLevel, true);

        Logger = new LoggerConfiguration()
            .MinimumLevel.Is(level)
            .Enrich.WithCorrelationId()
            .Enrich.WithProperty("Application", logConfiguration.ApplicationName)
            .Enrich.WithProperty("Environment", logConfiguration.Environment)
            .Enrich.WithProperty("TraceId",System.Diagnostics.Activity.Current?.TraceId.ToString()  ?? string.Empty)
            .Enrich.WithProperty("SpanId",System.Diagnostics.Activity.Current?.SpanId.ToString() ?? string.Empty)
            .WriteTo.Elasticsearch(sinkOptions)
            .CreateLogger();
    }
}
