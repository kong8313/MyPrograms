using System;
using Confirmit.CATI.Monitoring.Common;
using Confirmit.CATI.Monitoring.Common.StateData;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class EventInfo
    {
        public int? RecordingId { get; set; }
        public long? MonitoringId { get; set; }
        public DateTime Time { get; set; }
        public MonitoringMessageTypes Type { get; set; }
        public BaseStateData State { get; set; }
    }

    public class EventsBatchData
    {
        public DateTime ClientUtcTime { get; set; }
        public EventInfo[] Events { get; set; }
    }
}