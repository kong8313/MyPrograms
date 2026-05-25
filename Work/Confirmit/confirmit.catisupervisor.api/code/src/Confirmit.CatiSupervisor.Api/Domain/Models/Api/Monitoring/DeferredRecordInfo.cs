using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring
{
    public class DeferredRecordInfo
    {
        public int RecordId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Interviewer { get; set; }
        public DateTime LastEvent { get; set; }
        public DateTime FirstEvent { get; set; }
        public bool HasAudio { get; set; }
        public string TelephoneNumber { get; set; }
        public string RespondentName { get; set; }
        public string EncryptedData { get; set; }
        public int CompanyId { get; set; }
        public string ServerName { get; set; }
        public int InterviewDuration { get; set; }
    }
}
