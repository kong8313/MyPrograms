using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters
{
    public class FilteredBatchParameters : BatchParameters
    {
        public int SurveyId { get; set; }
        public int FilterId { get; set; }
        public bool ForceDispose { get; set; } = false;
        public int TimezoneId { get; set; }
        public CallStates Mode { get; set; }
        public SearchParameterCollection SearchParams { get; set; }

        public FilteredBatchParameters()
        {
        }

        public FilteredBatchParameters(int surveyId, int filterId, int timezoneId, CallStates mode, SearchParameterCollection searchParams)
        {
            SurveyId = surveyId;
            FilterId = filterId;
            Mode = mode;
            SearchParams = searchParams;
            TimezoneId = timezoneId;
        }

        public override BatchType Type => BatchType.Filtered;
    }
}