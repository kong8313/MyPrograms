using System;
using Confirmit.Configuration.Bootstrap;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures
{
    internal static class ServiceUriFactory
    {
        public static Uri GetServiceUri()
        {
            var environmentVariable = Environment.GetEnvironmentVariable("Confirmit__Deployment__Hostname");
            var ingressScheme = Environment.GetEnvironmentVariable("Confirmit__Ingress__Scheme");
            var ingressHostname = Environment.GetEnvironmentVariable("Confirmit__Ingress__Hostname");
            var ingressPort = Environment.GetEnvironmentVariable("Confirmit__Ingress__Port");
            
            if (!string.IsNullOrWhiteSpace(environmentVariable))
                return new Uri($"http://{environmentVariable}");

            if(BootstrapConfig.IsContainerEnvironment && !string.IsNullOrEmpty(ingressHostname))
            {
                var scheme = string.IsNullOrEmpty(ingressScheme) ? "https" : ingressScheme;
                var port = string.IsNullOrEmpty(ingressPort) ? "" : $":{ingressPort}";           
                return new Uri($"{scheme}://{ingressHostname}{port}/api/catiinterviewer");
            }

            return new Uri($"http://localhost/api/catiinterviewer");
        }
    }
}