namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class MoveAndRescheduleFilteredRequestParameters : FilteredRequestParameters
    {
        public Appointment Appointment { get; set; }
        public int StateId { get; set; }
    }
}