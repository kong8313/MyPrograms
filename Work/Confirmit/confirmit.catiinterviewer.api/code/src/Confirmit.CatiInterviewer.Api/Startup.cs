//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Confirmit.IPLockdown;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.NetCore.Api.Filters;
using Confirmit.NetCore.Authorization;
using Confirmit.NetCore.Identity.Api;
using Confirmit.NetCore.Rest;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Pyroscope.OpenTelemetry;

namespace Confirmit.CatiInterviewer.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            try
            {
                services.AddOptions();
                services.AddControllers(config =>
                    {
                        config.Filters.Add<ResponseMessageFilter>();
                        config.ConfigureConfirmitMvcOptions(Configuration);
                        config.ConfigureLocalMvcOptions();
                    })
                    .AddNewtonsoftJson(config =>
                    {
                        config.SerializerSettings.AdjustToConfirmitSettings();
                        config.ConfigureLocalMvcJsonOptions();
                    })
                    .AddLocalMvc(Configuration);

                services.AddConfirmitApiAuthentication();
                services.AddApiServices(Configuration.GetValue<string>("Confirmit:ApplicationName"));
                services.AddAuthorization(options =>
                {
                    options.DefaultPolicy = ConfirmitAuthorization.CreateDefaultPolicy(Configuration);
                    options.InvokeHandlersAfterFailure = false;
                });
                var openTelemetryBuilder = services.AddOpenTelemetry();
                openTelemetryBuilder
                    .ConfigureResource(resource => resource
                        .AddService(serviceName: Configuration.GetValue<string>("Confirmit:ServiceName"),
                            serviceVersion: Configuration.GetValue<string>("Confirmit:ServiceVersion"))
                        .AddAttributes(new Dictionary<string, object>(
                            Configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT") == "Development"
                                ? new Dictionary<string, object> { { "host.name", Environment.MachineName } }
                                : new Dictionary<string, object>()))
                    )
                    .UseOtlpExporter();
                var otelTracesExporter = Configuration.GetValue<string>("OTEL_TRACES_EXPORTER");
                if (!string.IsNullOrEmpty(otelTracesExporter) && !otelTracesExporter.Equals("none", StringComparison.OrdinalIgnoreCase))
                {
                    openTelemetryBuilder
                        .WithTracing(builder => builder
                            .AddSource(Configuration.GetValue<string>("Confirmit:ServiceName"))
                            .AddHttpClientInstrumentation()
                            .AddAspNetCoreInstrumentation(options =>
                            {
                                options.Filter = httpContext =>
                                {
                                    var userAgent = httpContext.Request.Headers.UserAgent.ToString();
                                    return !userAgent.StartsWith("kube-probe", StringComparison.OrdinalIgnoreCase)
                                           && !userAgent.StartsWith("Prometheus", StringComparison.OrdinalIgnoreCase);
                                };
                            })
                            .AddProcessor(new PyroscopeSpanProcessor())
                            .ConfigureLocalTracingTelemetry()
                        );
                    if(Configuration.GetValue<bool>("Confirmit:Trace:Instrumentation:RabbitMQ:Enabled"))
                    {
                        services.ConfigureOpenTelemetryTracerProvider(c => c.AddSource("Confirmit.RabbitMQ.Client"));
                    }
                }
                var otelMetricsExporter = Configuration.GetValue<string>("OTEL_METRICS_EXPORTER");
                if (!string.IsNullOrEmpty(otelMetricsExporter) && !otelMetricsExporter.Equals("none", StringComparison.OrdinalIgnoreCase))
                {
                    openTelemetryBuilder
                        .WithMetrics(metrics => metrics
                            .AddHttpClientInstrumentation()
                            .AddAspNetCoreInstrumentation()
                            .AddRuntimeInstrumentation()
                            .AddProcessInstrumentation()
                            .SetExemplarFilter(ExemplarFilterType.TraceBased)
                            .AddLocalMeters()
                        );
                }
                services.AddSingleton(new ActivitySource(Configuration.GetValue<string>("Confirmit:ServiceName")));
                services.AddLocalServices(Configuration);
                var healthChecksBuilder = services.AddHealthChecks()
                    .AddCheck("default_startup", () => HealthCheckResult.Healthy(), new[] {"ready"})
                    .ConfigureHealthChecks();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        // ReSharper disable once UnusedMember.Global
        public void Configure(IApplicationBuilder builder, IWebHostEnvironment env)
        {
            try
            {
                builder.UseMiddleware<IPLockdownMiddleware>();
                builder.UseRouting();
                builder.UseConfirmitApiAuthentication();
                builder.UseApiConfiguration("api/catiinterviewer", Configuration.GetValue<string>("Confirmit:ApplicationName"), Configuration.GetValue<bool>("Confirmit:Urls:Https"));
                builder.UseLocalConfiguration(env);
                builder.UseAuthorization();
                builder.UseEndpoints(config =>
                {
                    config.MapControllers().RequireAuthorization();
                    config.ConfigureEndpoints();
                    config.MapHealthChecks("/healthz/ready", new HealthCheckOptions()
                    {
                        Predicate = check => check.Tags.Contains("ready")
                    });
                    config.MapHealthChecks("/healthz/live", new HealthCheckOptions()
                    {
                        Predicate = check => !check.Tags.Contains("ready")
                    });
                    config.MapHealthChecks("/healthz/scope").RequireAuthorization();
                });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}
