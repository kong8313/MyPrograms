using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ILookupCallQueries
    {
        Task<LookupCall> LookupCallForAutomaticModeAsync(int companyId, int personId);
        Task<LookupCall> LookupCallForSurveyAssignmentModeAsync(int companyId, int personId, int surveyId);
        Task<LookupCall> LookupCallForManualModeAsync(int companyId, int personId, int surveyId, int interviewId);
        Task<LookupCall> LookupCallForSurveyAssignmentModeClusteredAsync(int companyId,
            int personId, int surveyId);
    }
}