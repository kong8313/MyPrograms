using Confirmit.CATI.Monitoring.Common.StateData;
using System;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Events
{
    public class MonitoringEvent
    {
        public DateTime TimeStamp { get; set; }

        public int MessageType { get; set; }

        public BaseStateData Data { get; set; }
    }
}
