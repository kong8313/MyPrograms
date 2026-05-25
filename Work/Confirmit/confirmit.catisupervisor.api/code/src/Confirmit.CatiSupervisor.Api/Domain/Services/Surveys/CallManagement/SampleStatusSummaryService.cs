using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;

public class SampleStatusSummaryService
{
    private readonly SurveysQueries _surveysQueries;
    private readonly SqlFilterProvider _sqlFilterProvider;
    private readonly SqlFilterService _sqlFilterService;
    private readonly SampleStatusSummaryQueries _sampleStatusSummaryQueries;

    public SampleStatusSummaryService(
        SurveysQueries surveysQueries,
        SqlFilterProvider sqlFilterProvider,
        SqlFilterService sqlFilterService,
        SampleStatusSummaryQueries sampleStatusSummaryQueries)
    {
        _surveysQueries = surveysQueries;
        _sqlFilterProvider = sqlFilterProvider;
        _sqlFilterService = sqlFilterService;
        _sampleStatusSummaryQueries = sampleStatusSummaryQueries;
    }

    public async Task<IEnumerable<SampleStatusSummaryItem>> GetSampleStatusSummary(int companyId, string projectId, int? filterId, bool excludeFreshSample)
    {
        var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
        if (survey == null)
            throw new ApiException(HttpStatusCode.NotFound, $"Survey with Id {projectId} not found");

        var filter = await _sqlFilterProvider.TryToGetFilter(filterId, survey.Sid);

        if (filter == null && filterId != null && filterId != 0)
            throw new UserMessageException( $"Filter with Id {filterId.Value} does not exist", FailedRequestReasons.FilterNotFound);

        if (excludeFreshSample)
        {
            filter = _sqlFilterService.ExtendFilter(filter, new[] {
                new SqlCondition("TransientState", TableTypes.Interview,
                    FilterOperator.NotEqual, ((int)CallOutcome.FreshSample).ToString(), VariableTypes.Integer, false)
            });
        }

        string selectInterviewsQuery = _sqlFilterService.GenerateQuery(
            filter,
            survey.Sid,
            survey.StateGroupId);

        var res = await _sampleStatusSummaryQueries.GetStatusSummaryQueries(companyId, survey.Sid, selectInterviewsQuery);

        return res;
    }
}