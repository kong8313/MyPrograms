using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using SupervisorService;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class CallTransferService : ICallTransferService
    {
        private readonly ICallTransferQueries _callTransferQueries;

        public CallTransferService(ICallTransferQueries callTransferQueries)
        {
            _callTransferQueries = callTransferQueries;
        }


        public async Task<IEnumerable<ExternalTransferTargetInfo>> GetExternalTransferTargets(int companyId, int surveyId)
        {
            return await _callTransferQueries.GetExternalTransferTargets(companyId, surveyId);
        }
    }
}
