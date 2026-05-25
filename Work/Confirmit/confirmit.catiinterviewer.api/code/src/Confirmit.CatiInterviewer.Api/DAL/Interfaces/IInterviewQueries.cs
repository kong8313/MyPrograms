using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IInterviewQueries
    {
        Task<Interview> GetAsync(int companyId, int surveyId, int interviewId);

        Task<DataTable> GetSurveyInterviews(int companyId, int surveyId, int personId, AssignmentListMode personAssignmentMode, int dialTypeId,
            List<string> searchableColumnNames, string filterQuery, DynamicParameters filterParams, int? interviewsCountShownInManualMode,
            bool orderByPriority, bool useRandomization, int randomizationPoolSize, bool manualCallsInsideShiftOnly);

        Task<int> IncrementCallAttemptCount(string projectId, int interviewId);
        
        Task<int> GetCallAttemptCount(string projectId, int interviewId);

        Task<int> GetNextLinkedInterviewSessionId(int companyId);

        Task SetInterviewStatusToBlacklist(int companyId, int surveyId, int interviewId);

        Task SetCallStateAsToBeDeleted(int companyId, int surveyId, int interviewId);
        Task<(int?, string)> GetItsAndStatusFromSurvey(string projectId, int interviewId);
    }
}