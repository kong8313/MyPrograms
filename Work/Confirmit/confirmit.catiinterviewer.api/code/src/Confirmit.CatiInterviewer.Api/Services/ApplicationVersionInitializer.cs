using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class ApplicationVersionInitializer : IHostedService
    {
        private readonly IConfigurationService _configurationService;
        private readonly IConfiguration _configuration;

        public ApplicationVersionInitializer(IConfigurationService configurationService, IConfiguration configuration)
        {
            _configurationService = configurationService;
            _configuration = configuration;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            string currentVersion = _configuration.GetValue<string>("Confirmit:ServiceVersion");
            _configurationService.SetClientVersion(AppType.CatiInterviewerApi, currentVersion);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}