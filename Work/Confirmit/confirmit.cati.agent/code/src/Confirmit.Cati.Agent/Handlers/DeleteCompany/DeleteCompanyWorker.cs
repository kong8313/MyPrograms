using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.Handlers.DeleteCompany
{
    internal class DeleteCompanyWorker : IDeleteCompanyWorker
    {
        private readonly ILogger _logger;
        private readonly ICompanySynchronizationService _companySynchronizationService;

        public DeleteCompanyWorker(
            ILogger<DeleteCompanyWorker> logger, ICompanySynchronizationService companySynchronizationService)            
        {
            _logger = logger;
            _companySynchronizationService = companySynchronizationService;
        }

        public async Task Execute(DeleteCompanyMessage message)
        {
            using (var metrics = CatiAgentMetrics.MessageHandlingStarted("DeleteCompany"))
            using (_logger.BeginDeleteCompanyScope(message))
            {
                _logger.LogInformation($"A request about removing company with id {message.CompanyId} received");

                var success = await _companySynchronizationService.SynchronizeSafely(message.CompanyId);

                if (success)
                {
                    _logger.LogInformation(
                        $"A request about removing company with id {message.CompanyId} was handled successfully");
                }
                else
                {
                    metrics.Fail();
                }
            }
        }
    }
}