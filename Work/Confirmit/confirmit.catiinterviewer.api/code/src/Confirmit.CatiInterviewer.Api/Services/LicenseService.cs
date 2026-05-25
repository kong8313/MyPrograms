using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class LicenseService
    {
        private readonly IAuthoringService _authoringService;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly ITaskQueries _taskQueries;

        public LicenseService(IAuthoringService authoringService, ISqlConnectionProvider sqlConnectionProvider, ITaskQueries taskQueries)
        {
            _authoringService = authoringService;
            _sqlConnectionProvider = sqlConnectionProvider;
            _taskQueries = taskQueries;
        }

        public async Task<bool> CheckIfMaxConcurrentInterviewersCountExceeded(AgentType personAgentType, int companyId)
        {
            if (personAgentType == AgentType.IvrAgent)
            {
                return true;
            }

            var maximumCatiInterviewers = await _authoringService.GetMaximumCatiInterviewers(companyId);

            int loggedInInterviewersCount = await _taskQueries.GetLoggedInInterviewersCount(companyId);

            return loggedInInterviewersCount < maximumCatiInterviewers;
        }

    }
}
