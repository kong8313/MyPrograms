using System;
using Confirmit.CATI.Monitoring.Common.StateData;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring
{
    public class MonitoringEvent
    {
        public DateTime TimeStamp { get; set; }

        public int MessageType { get; set; }

        public BaseStateData Data { get; set; }
    }
}
