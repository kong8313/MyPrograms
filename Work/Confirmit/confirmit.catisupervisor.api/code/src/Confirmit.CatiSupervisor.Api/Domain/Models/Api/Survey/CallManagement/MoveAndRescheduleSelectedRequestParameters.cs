namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class MoveAndRescheduleSelectedRequestParameters : SelectedRequestParameters
    {
        public int StateId { get; set; }
        public Appointment Appointment { get; set; }
    }
}