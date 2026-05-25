using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.Handlers.CompanyAddonsChanged
{
    internal class CompanyAddonsChangedWorker : ICompanyAddonsChangedWorker
    {
        private readonly ILogger _logger;
        private readonly ICompanySynchronizationService _companySynchronizationService;

        public CompanyAddonsChangedWorker(
            ILogger<CompanyAddonsChangedWorker> logger, ICompanySynchronizationService companySynchronizationService)
        {
            _logger = logger;
            _companySynchronizationService = companySynchronizationService;
        }

        public async Task Execute(CompanyAddonsChangedMessage message)
        {
            using (var metrics = CatiAgentMetrics.MessageHandlingStarted("CompanyAddonsChanged"))
            using (_logger.BeginCompanyAddonsChangedScope(message))
            {
                _logger.LogInformation($"A request about addons changing for company with id {message.CompanyId} received");

                var success = await _companySynchronizationService.SynchronizeSafely(message.CompanyId);

                if (success)
                {
                    _logger.LogInformation($"A request about addons changing for company with id {message.CompanyId} was handled successfully");
                }
                else
                {
                    metrics.Fail();
                }
            }
        }
    }
}