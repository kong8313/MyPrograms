using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ISurveyQueries
    {
        Task<Survey> GetAsync(int companyId, int surveyId);
        Task<Survey> GetAsync(int companyId, string projectId);
        Task<IEnumerable<Survey>> GetSurveysByIdsAsync(int companyId, IEnumerable<int> surveyIds);
        Task<IEnumerable<Survey>> GetOpenedSurveysForInterviewer(int companyId, int personId);
        Task<ExtendedStatusInfo> GetExtendedStatusAsync(int companyId, int stateGroupId, int extendedStatus);
        Task<(int defaultLanguageId, IReadOnlySet<int> surveyLanguageIds)> GetLanguages(int companyId, string projectId);
        Task<string> GetRespondentLanguageId(int companyId, string projectId, int respondentId);
        Task<int> GetTotalInterviewsByITS(int companyId, int surveyId, CallOutcome callOutcome);
        Task<AggregatedSurveyStats> GetAggregatedSurveyMetrics(int companyId, int surveyId);
        Task<int?> GetSurveyTarget(int companyId, int surveyId);
    }
}