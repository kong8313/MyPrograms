//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.NetCore.Client.ServiceResolving;
using Confirmit.NetCore.Logging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace Confirmit.CatiInterviewer.Api
{
    public class Program
    {
        public static async Task<int> Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Error()
                .MinimumLevel.Override("Confirmit", LogEventLevel.Information)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .CreateLogger();

            try
            {
                DatabaseConfiguration.ConfigureDatabase();
                Log.Information("Starting web host");
                var uriResolver = await UriResolverFactory.CreateServiceUriResolver("Confirmit.CatiInterviewer.Api");
                await Host
                    .CreateDefaultBuilder(args)
                    .ConfigureWebHostDefaults(configure =>
                    {
                        configure.CaptureStartupErrors(false);
                        configure.UseApiWebHostConfiguration<Startup>(uriResolver);
                    })
                    .ConfigureAppConfiguration((hostingContext, config) =>
                    {
                        config.AddEnvironmentVariables();
                        config.AddKeyPerFile("/etc/confirmit/secrets", true, false);
                        config.AddCommandLine(args);
                    })
                    .UseSerilog((hostingContext, loggerConfiguration) =>
                    {
                        loggerConfiguration.ConfigureConfirmitLogging(hostingContext.Configuration);
                    })
                    .Build()
                    .RunAsync();
                return 0;
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Host terminated unexpectedly");
                return 1;
            }
            finally
            {
                await Log.CloseAndFlushAsync();
            }
        }
    }
}
