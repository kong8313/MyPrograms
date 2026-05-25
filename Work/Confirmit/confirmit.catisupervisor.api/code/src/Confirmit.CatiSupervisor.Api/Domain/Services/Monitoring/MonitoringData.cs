using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring
{
    public class MonitoringData
    {
        public string MonitoringSessionId { get; set; }
        public string InterviewerName { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int InterviewId  { get; set; }
        public string Position { get; set; }
        public byte InterviewState { get; set; }
        public DateTime? TimeCallDelivered { get; set; }
        public string ErrorMessage { get; set;}
    }
}
