using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IAuthoringService
    {
        Task<int> GetMaximumCatiInterviewers(int companyId);
        Task<IEnumerable<InterviewHistoryEntry>> GetInterviewHistoryWithValidBackTo(string projectId,
            string respondentIdentity, int languageId, string domain);
        Task<IEnumerable<LanguageInfo>> GetSurveyLanguages(int companyId, string projectId);
    }
}
