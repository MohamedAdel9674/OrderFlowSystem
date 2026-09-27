using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OrderFlow.Application.Common;
namespace OrderFlow.Api.Extensions
{
    public static class AddMetricsAndTracing
    {
        public static IServiceCollection AddCustomMetricsAndTracing(this IServiceCollection services)
        {
            var resourceBuilder = ResourceBuilder.CreateDefault().AddService("OrderFlow.Api");

            services.AddOpenTelemetry()
                .WithTracing(tracing =>
                {
                    tracing
                        .SetResourceBuilder(resourceBuilder)
                        .AddSource(DiagnosticsConfig.ActivitySource.Name)
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddConsoleExporter(); 
                })
                .WithMetrics(metrics =>
                {
                    metrics
                        .SetResourceBuilder(resourceBuilder)
                        .AddMeter(DiagnosticsConfig.Meter.Name)
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddPrometheusExporter(); 
                });

            return services;
        }
    }
}
