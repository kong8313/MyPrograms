using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace Confirmit.CatiSupervisor.Api.Controllers.CallManagement;

[ApiController]
[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
[Route("callmanagement/{projectId}/operations")]
public class CallManagementOperationsController : ControllerBase
{
    private readonly CallManagementOperationsService _callManagementOperationsService;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly SurveyService _surveyService;
    private readonly FilteredBatchParametersProvider _filteredBatchParametersProvider;

    public CallManagementOperationsController(
        CallManagementOperationsService callManagementOperationsService, SurveyService surveyService,
        IUserInfoProvider userInfoProvider, FilteredBatchParametersProvider filteredBatchParametersProvider)
    {
        _callManagementOperationsService = callManagementOperationsService;
        _userInfoProvider = userInfoProvider;
        _filteredBatchParametersProvider = filteredBatchParametersProvider;
        _surveyService = surveyService;
    }

    [HttpPost("edit/selected")]
    public async Task<IActionResult> EditSelectedCalls(string projectId,
        [FromBody] EditSelectedCallsParameters parameters)
    {
        var survey = await _surveyService.TryGetSurvey(_userInfoProvider.CompanyId, projectId);

        var batchParameters = new SelectedBatchParameters(parameters.Ids);
        var asyncOperation = await _callManagementOperationsService.EnqueueEditCalls(survey, batchParameters, parameters);

        return Ok(asyncOperation);
    }

    [HttpPost("edit/filtered")]
    [SwaggerOData]
    public async Task<IActionResult> EditFilteredCalls(string projectId, [FromBody] CallProperties callProperties,
        [FromServices] ODataQueryOptions<InterviewsListItemOdata> options)
    {
        var survey = await _surveyService.TryGetSurvey(_userInfoProvider.CompanyId, projectId);

        var batchParameters = await _filteredBatchParametersProvider.GetFilteredBatchParameters(options, survey.Sid);
        var asyncOperation = await _callManagementOperationsService.EnqueueEditCalls(survey, batchParameters, callProperties);

        return Ok(asyncOperation);
    }
}