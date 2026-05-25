using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface ICallCenterService
    {
        Task<CallCenterInfo> GetAsync(int companyId, int callCenterId);
    }
}
