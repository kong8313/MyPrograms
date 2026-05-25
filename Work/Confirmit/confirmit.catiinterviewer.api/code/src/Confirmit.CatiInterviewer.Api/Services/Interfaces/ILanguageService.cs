using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface ILanguageService
    {
        Task<List<LanguageInfo>> GetSurveyLanguages(int companyId, string projectId);
    }
}
