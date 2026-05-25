namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public static class AlertType
    {
        public static readonly string SchedulingError = "SchedulingError";
        public static readonly string NoCalls = "NoCallsState";
        public static readonly string Waiting = "WaitingState";
        public static readonly string Selecting = "SelectingState";
    }
}
