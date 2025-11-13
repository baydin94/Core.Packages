using Core.CrossCuttingConcerns.Serilog.Messages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Core.CrossCuttingConcerns.Monitoring.OpenTelemetry;

public static class OpenTelemetryServiceRegistration
{
    public static IServiceCollection AddOpenTelemetryMonitoring(this IServiceCollection services, IConfiguration configuration)
    {
        OpenTelemetryConfiguration otelConfig = configuration.GetSection("OpenTelemetry").Get<OpenTelemetryConfiguration>() ?? throw new Exception(SeriLogMessages.NullOptionsMessage);

        var builder = services.AddOpenTelemetry();

        if (otelConfig.EnableTracing)
        {
            builder.WithTracing(tracer =>
            {
                tracer
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(otelConfig.ServiceName))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSqlClientInstrumentation(opt =>
                    {
                        opt.RecordException = true;
                        opt.EnrichWithSqlCommand = (activity, command) =>
                        {
                            if (command is System.Data.Common.DbCommand dbCommand)
                            {
                                activity.SetTag("db.statement", dbCommand.CommandText);
                            }
                        };
                    })
                    .AddOtlpExporter(opt =>
                    {
                        opt.Endpoint = new Uri(otelConfig.OtlpEndpoint);
                    });
            });
        }

        if (otelConfig.EnableMetrics)
        {
            builder.WithMetrics(meter =>
            {
                meter
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(otelConfig.ServiceName))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddOtlpExporter(opt =>
                    {
                        opt.Endpoint = new Uri(otelConfig.OtlpEndpoint);
                    });
            });
        }

        return services;

    }
}
