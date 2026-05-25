//==== DO NOT MODIFY THIS FILE ====
using System.IO;
using Confirmit.Configuration;
using Confirmit.NetCore.ApplicationHealth;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.Identity.Sdk;
using Confirmit.NetCore.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Prometheus;
using Serilog;

namespace Confirmit.Cati.Agent;

public class AgentHostBuilder
{
    public static IHostBuilder Build(
        string[] args, 
        IConfirmitServiceUriResolver uriResolver)
    {
        new ConfigurationLoader().LoadConfiguration();
        var builder = new HostBuilder()
            .UseContentRoot(Directory.GetCurrentDirectory())
            .ConfigureAppConfiguration((_, config) =>
            {
                config.AddJsonFile("appsettings.json", false, false);
                config.AddEnvironmentVariables();
                config.AddKeyPerFile("/etc/confirmit/secrets", true, false);
                config.AddCommandLine(args);
            })
            .UseSerilog((hostingContext, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ConfigureConfirmitLogging(hostingContext.Configuration);
            });
        builder.ConfigureServices((hostContext, services) =>
        {
            ConfigureHostServices(uriResolver, services, hostContext);
        });

        return builder;
    }

    public static void ConfigureHostServices(
        IConfirmitServiceUriResolver uriResolver,
        IServiceCollection services,
        HostBuilderContext hostContext)
    {
            services.AddOptions();
            services.Configure<ApplicationHealthSettings>(
                hostContext.Configuration.GetSection("Confirmit:ApplicationHealthSettings"));
            services.AddSingleton(uriResolver);
            services.Configure<AgentSettings>(hostContext.Configuration.GetSection("Confirmit:Agent"));
            services.Configure<MetricsSettings>(hostContext.Configuration.GetSection("Confirmit:Metrics"));
            var metricsEnabled = bool.Parse(hostContext.Configuration["Confirmit:Metrics:Enabled"]??"false");
            services.AddConfirmitClientServices();
            var httpClientBuilder = services.AddConfirmitIdentityHttpClient();
            if (metricsEnabled)
                httpClientBuilder.UseHttpClientMetrics();
            services.AddSingleton<IApplicationHealth, ApplicationHealth>();
            services.AddLocalServices(hostContext);
            if (!Confirmit.Configuration.Bootstrap.BootstrapConfig.IsContainerEnvironment)
            {
                services.AddTransient<MonitorMeFileWatchFilter>();
                services.AddTransient<MonitorAllFileWatchFilter>();
                services.AddHostedService<FileWatcherService<MonitorMeFileWatchFilter>>();
                services.AddHostedService<FileWatcherService<MonitorAllFileWatchFilter>>();
            }
            services.AddHostedService<HealthCheckService>();
            services.AddHostedService<MetricsService>();
    }
}
