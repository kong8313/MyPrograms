using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class PersonMonitoring
    {
        public int PersonId { get; set; }
        public long SessionId { get; set; }
        public string SupervisorName { get; set; }
        public string TelephoneNumber { get; set; }
        public bool IsWebMonitoring { get; set; }
        public bool IsLiveMonitoringEnabled { get; set; }
    }
}
