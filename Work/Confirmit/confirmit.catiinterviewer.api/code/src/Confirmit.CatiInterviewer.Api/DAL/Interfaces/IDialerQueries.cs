using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IDialerQueries
    {
        Task<DialerInfo> GetAsync(int companyId, int dialerId);
        Task<DialerConfigurationParameters> GetDialerConfigurationParameters(int companyId, int dialerId);
        Task<DialerInfo[]> GetAllAsync(int companyId);
        Task<int?> GetActiveDialerIdForSurveyAsync(int companyId, int surveyId, DialType dialType, int[] dialerIds);
    }
}
