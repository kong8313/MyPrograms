using MultimodeSupervisorService;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring
{
    public class AudioMonitoringStatus
    {
        public bool IsCoachingModeAllowed { get; set; }
        public bool IsBargingModeAllowed { get; set; }
        public MonitorMode MonitorMode { get; set; }
        public string TelephoneNumber { get; set; } = string.Empty;
        public bool IsMonitoringAudio { get; set; }
        public bool CanMonitorAudio { get; set; }
    }
}