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
[Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
[ApiController]
[Produces("application/json")]
[Route("surveys/{projectId}/interviewersearchablefields")]
public class InterviewerSearchableFieldsController : ControllerBase
{
    private readonly SearchableFieldsService _searchableFieldsService;
    private readonly SurveyService _surveyService;
    private readonly IUserInfoProvider _userInfoProvider;
    
    public InterviewerSearchableFieldsController(
        SearchableFieldsService searchableFieldsService, 
        SurveyService surveyService, 
        IUserInfoProvider userInfoProvider)
    {
        _searchableFieldsService = searchableFieldsService;
        _surveyService = surveyService;
        _userInfoProvider = userInfoProvider;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InterviewerSearchableFieldForSelection>>> Get(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;

        var survey = await _surveyService.TryGetSurvey(companyId, projectId);
        
        var fields = await _searchableFieldsService.GetInterviewerSearchableFields(survey);

        return Ok(fields);
    }

    [HttpPut]
    public async Task<IActionResult> Update(string projectId, [FromBody]InterviewerSearchableFieldForSelectionUpdateModel[] parameters)
    {
        var companyId = _userInfoProvider.CompanyId;

        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        await _searchableFieldsService.UpdateInterviewerSearchableFields(companyId, survey, parameters);

        return NoContent();
    }
}