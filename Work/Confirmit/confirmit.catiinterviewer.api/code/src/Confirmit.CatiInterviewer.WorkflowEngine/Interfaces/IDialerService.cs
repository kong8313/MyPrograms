using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IDialerService
    {
        Task<bool> DoesDialerSupportSoftphoneIntegration(int companyId, int dialerId);
        Task<bool> DoesDialerSupportCustomIvrPipeline(int companyId, int dialerId);
        Task<bool> IsDialerInitializedAndAvailable(int companyId, int dialerId);
        Task<DialerInfo> GetDialerByIdAsync(int companyId, int dialerId);
    }
}
