using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Refit;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    public class RecordedInterviewsInfo
    {
        public object[] MonitoringEvents { get; set; }
        public string InterviewerName { get; set; }
    }

    [Headers("Accept: application/json")]
    public interface IRecordedInterviews
    {
        [Get("/recordedinterviews")]
        Task<HttpResponseMessage> GetRecordedInterviews([AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);

        [Get("/recordedinterviews/{recordId}")]
        Task<RecordedInterviewsInfo> GetRecordedInterviewEvents(int recordId);

        [Patch("/recordedinterviews/{recordId}")]
        Task<HttpResponseMessage> ChangeRecordedInterviewRetentionStatus(int recordId, RetainedMonitoringRecordData retainedMonitoringRecordData);

        [Get("/recordedinterviews/retained/count")]
        Task<int> GetRetainedRecordedInterviewsNumber();

        [Get("/recordedinterviews/audiofile")]
        Task<HttpResponseMessage> GetAudioFile(int dialerId, string audioUrl);
        
        [Get("/recordedinterviews/deferredinfo")]
        Task<List<DeferredRecordInfo>> GetDeferredRecordInfo(string projectId, int interviewId, bool withEncryptedData, int companyId, string initialQuestion = "");

    }
}
