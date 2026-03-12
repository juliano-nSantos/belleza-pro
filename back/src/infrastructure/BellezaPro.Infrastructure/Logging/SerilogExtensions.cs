using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Sinks.Grafana.Loki;

namespace BellezaPro.Infrastructure.Logging
{
    public static class SerilogExtensions
    {
        public static void AddLokiLogging(this WebApplicationBuilder builder)
        {
            var lokiUrl = builder.Configuration["Loki:Url"]!;
            var lokiUser = builder.Configuration["Loki:Username"]!;
            var lokiPass = builder.Configuration["Loki:Password"]!;
            var serviceName = builder.Configuration["ApplicationName"]!;

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithEnvironmentName()
                .Enrich.WithThreadId()
                .Enrich.WithProcessId()
                .Enrich.WithExceptionDetails()
                .WriteTo.GrafanaLoki(
                    lokiUrl,
                    credentials: new LokiCredentials
                    {
                        Login = lokiUser,
                        Password = lokiPass
                    },
                    labels: new[]
                    {
                        new LokiLabel { Key = "service_name", Value = serviceName },
                        new LokiLabel { Key = "environment", Value = builder.Environment.EnvironmentName }
                    })
                .CreateLogger();

            builder.Logging.ClearProviders();
            builder.Host.UseSerilog();
        }
    }
}
