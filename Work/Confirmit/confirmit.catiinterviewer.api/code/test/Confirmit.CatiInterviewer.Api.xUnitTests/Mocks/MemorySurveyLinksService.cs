using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemorySurveyLinksService: ISurveyLinksService
    {
        public Task<string> GetInterviewUrl(string projectId, int? languageId, int? respondentId, string respondentSid, int? catiInterviewerId,
            int companyId, bool isEnforceCatiHostNameForSurveysEnabled)
        {
            return Task.FromResult(InterviewUrlBuilder.SetLanguageInUrl("http://testcati/interviewurl", languageId ?? 1));
        }
    }
}
