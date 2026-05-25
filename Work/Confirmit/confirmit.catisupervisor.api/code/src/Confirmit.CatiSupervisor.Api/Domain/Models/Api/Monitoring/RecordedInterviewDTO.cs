using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring
{
    public class RecordedInterviewDTO
    {
        public List<MonitoringEvent> MonitoringEvents { get; set; }
        public string InterviewerName { get; set; }
        public string Comment { get; set; }
        public bool IsRetained { get; set; }
    }
}
