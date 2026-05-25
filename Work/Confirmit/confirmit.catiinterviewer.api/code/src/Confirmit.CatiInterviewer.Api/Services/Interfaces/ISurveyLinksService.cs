using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface ISurveyLinksService
    {
        Task<string> GetInterviewUrl(string projectId, int? languageId, int? respondentId,
            string respondentSid, int? catiInterviewerId, int companyId, bool isEnforceCatiHostnameEnabled);
    }
}
