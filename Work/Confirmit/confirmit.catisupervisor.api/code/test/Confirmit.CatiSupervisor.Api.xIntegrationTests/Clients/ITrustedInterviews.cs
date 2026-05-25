using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using ManagementMultimodeInstance;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ITrustedInterviews
    {
        [Get("/service/surveys/{projectId}/interviews/{interviewId}")]
        Task<ApiResponse<Interview>> GetInterview(string projectId, int interviewId);
        
        [Get("/service/surveys/{projectId}/interviews/{interviewId}")]
        Task<ApiResponse<Interview>> GetInterview(string projectId, int interviewId, int companyId);
        
        [Get("/service/surveys/{projectId}/interviews/{interviewId}/dialingattempts")]
        Task<IEnumerable<CatiDialingAttempt>> GetInterviewDialingAttempts(string projectId, int interviewId, int companyId);
        
        [Post("/service/surveys/{projectId}/interviews/{interviewId}/voicerecording")]
        Task<HttpResponseMessage> StartVoiceRecording(
            string projectId, int interviewId, int companyId, string label);

        [Delete("/service/surveys/{projectId}/interviews/{interviewId}/voicerecording")]
        Task<HttpResponseMessage> StopVoiceRecording(
            string projectId, int interviewId, int companyId, string stopRecordingMode);

        [Post("/service/surveys/{projectId}/interviews/{respondentId}")]
        Task<HttpResponseMessage> AddInterview(string projectId, int respondentId, int companyId, int its);
        
        [Post("/service/surveys/{projectId}/interviews/{interviewId}/history")]
        Task<HttpResponseMessage> SendProductivityReportData(int companyId, string projectId, 
            int interviewerId, int interviewId, string status,
            int currentDuration, DateTime interviewEnd, string respondentName,
            string telephoneNumber, int lastChannelId);

    }
}