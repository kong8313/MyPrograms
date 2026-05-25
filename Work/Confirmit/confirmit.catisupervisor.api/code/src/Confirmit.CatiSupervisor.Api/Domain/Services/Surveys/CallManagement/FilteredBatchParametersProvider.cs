using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.OData.Query;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;

public class FilteredBatchParametersProvider
{
    private readonly ITimezoneService _timezoneService;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly SqlFilterService _filterService;

    public FilteredBatchParametersProvider(SqlFilterService filterService, ITimezoneService timezoneService, IUserInfoProvider userInfoProvider)
    {
        _filterService = filterService;
        _timezoneService = timezoneService;
        _userInfoProvider = userInfoProvider;
    }

    public async Task<FilteredBatchParameters> GetFilteredBatchParameters(ODataQueryOptions options, int surveyId)
    {
        var conditions = ODataFilterConverter.ConvertODataFilterToSqlConditions(options);
        var filter = await _filterService.GetExtendedFilter(null, surveyId, conditions);
        var filterId = await _filterService.AddTempFilter(filter, surveyId);

        return new FilteredBatchParameters()
        {
            FilterId = filterId,
            ForceDispose = filterId > 0,
            Mode = CallStates.Scheduled,
            SurveyId = surveyId,
            TimezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(_userInfoProvider.CompanyId)
        };
    }
}