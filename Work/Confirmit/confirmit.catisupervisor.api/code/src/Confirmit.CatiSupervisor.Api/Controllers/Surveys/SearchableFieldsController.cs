using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[ApiController]
[Produces("application/json")]
[Route("surveys/{projectId}/searchablefields")]
public class SearchableFieldsController : ControllerBase
{
    private readonly SearchableFieldsService _searchableFieldsService;
    private readonly SurveyService _surveyService;
    private readonly IUserInfoProvider _userInfoProvider;

    public SearchableFieldsController(SearchableFieldsService searchableFieldsService, SurveyService surveyService, IUserInfoProvider userInfoProvider)
    {
        _searchableFieldsService = searchableFieldsService;
        _surveyService = surveyService;
        _userInfoProvider = userInfoProvider;
    }

    [HttpGet]
    [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
    public async Task<ActionResult<IEnumerable<SearchableFieldForSelection>>> Get(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;

        var survey = await _surveyService.TryGetSurvey(companyId, projectId);
        
        var fields = await _searchableFieldsService.GetSearchableFields(survey);

        return Ok(fields);
    }

    [HttpPut]
    [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
    public async Task<IActionResult> Update(string projectId, [FromBody]SearchableFieldForSelectionUpdateModel[] parameters)
    {
        var companyId = _userInfoProvider.CompanyId;

        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        var result = await _searchableFieldsService.UpdateSearchableFields(survey, companyId, parameters);
        if (result == false)
            return BadRequest("MaxSelectedRowsAlertConfirmitVariables");

        return NoContent();
    }
}