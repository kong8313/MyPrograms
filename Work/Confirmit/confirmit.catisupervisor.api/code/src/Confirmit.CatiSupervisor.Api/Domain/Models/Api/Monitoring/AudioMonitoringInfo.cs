using MultimodeSupervisorService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring
{
    public class AudioMonitoringInfo
    {
        public string SupervisorName { get; set; }
        public int InterviewerSID { get; set; }
        public string TelephoneNumber { get; set; }
        public string SessionID { get; set; }
        public MonitorMode MonitorMode { get; set; }
    }
}