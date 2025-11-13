namespace Core.CrossCuttingConcerns.Monitoring.OpenTelemetry;

public class OpenTelemetryConfiguration
{
    public string ServiceName { get; set; }
    public string OtlpEndpoint { get; set; }
    public bool EnableTracing { get; set; }
    public bool EnableMetrics { get; set; }
    public bool EnableLogging { get; set; }

    public OpenTelemetryConfiguration()
    {
        ServiceName = string.Empty;
        OtlpEndpoint = string.Empty;
    }

    public OpenTelemetryConfiguration(string serviceName, string otlpEndpoint, bool enableTracing, bool enableMetrics, bool enableLogging)
    {
        ServiceName = serviceName;
        OtlpEndpoint = otlpEndpoint;
        EnableTracing = enableTracing;
        EnableMetrics = enableMetrics;
        EnableLogging = enableLogging;
    }
}
