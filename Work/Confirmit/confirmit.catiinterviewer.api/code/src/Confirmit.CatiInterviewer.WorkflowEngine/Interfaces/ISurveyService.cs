using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface ISurveyService
    {
        Task<SurveyInfo> GetAsync(int companyId, int surveyId);
        Task<SurveyInfo> GetAsync(int companyId, string projectId);
        Task<int> GetSurveyIdByProjectIdAsync(int companyId, string projectId);
        string CampaignIdToProjectId(long campaignId);
        Task<SurveyInfo> GetDefaultTelephonySurveyAsync(int companyId, int personId);
        Task SaveAlternativeNumberAsync(int companyId, int surveyId, string phoneNumber, int interviewId);
        Task<ExtendedStatusInfo> GetExtendedStatusAsync(int companyId, int stateGroupId, int extendedStatus);
    }
}