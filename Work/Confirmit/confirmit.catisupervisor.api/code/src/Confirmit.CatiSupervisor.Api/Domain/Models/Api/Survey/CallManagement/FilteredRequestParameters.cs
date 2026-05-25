namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class FilteredRequestParameters
    {
        public int? FilterId { get; set; }
        public int? TimezoneId { get; set; }
        public CallStates SelectedCallState { get; set; }
        public SearchParameterCollection SearchParams { get; set; }
    }
}