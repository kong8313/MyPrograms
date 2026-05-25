
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface ICallTransferService
    {
        Task<IEnumerable<ExternalTransferTargetInfo>> GetExternalTransferTargets(int companyId, int surveyId);
    }
}