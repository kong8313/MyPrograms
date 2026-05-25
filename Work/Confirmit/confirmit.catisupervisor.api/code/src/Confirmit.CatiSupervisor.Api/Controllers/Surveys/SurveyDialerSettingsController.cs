using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
[ApiController]
[Produces("application/json")]
[Route("surveys/{projectId}/dialersettings")]
public class SurveyDialerSettingsController : ControllerBase
{
    private readonly SurveyDialerSettingsService _surveyDialerSettingsService;
    private readonly IUserInfoProvider _userInfoProvider;

    public SurveyDialerSettingsController(SurveyDialerSettingsService surveyDialerSettingsService, IUserInfoProvider userInfoProvider)
    {
        _surveyDialerSettingsService = surveyDialerSettingsService;
        _userInfoProvider = userInfoProvider;
    }

    [HttpGet]
    public async Task<ActionResult<SurveyDialerSettings>> GetDialerSettings(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        var res = await _surveyDialerSettingsService.GetDialerSettings(companyId, projectId);
        if (res == null)
            return NotFound();

        return Ok(res);
    }

    [HttpPatch]
    public async Task<ActionResult> PatchDialerSettings(string projectId, PatchSurveyDialerSettings patchSurveyDialerSettings)
    {
        var companyId = _userInfoProvider.CompanyId;
        var res = await _surveyDialerSettingsService.PatchDialerSettings(companyId, projectId, patchSurveyDialerSettings);
        if (!res)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Resets survey dialer settings to default.
    /// </summary>
    /// <returns></returns>
    [HttpDelete]
    public async Task<ActionResult> ResetDialerParameters(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        var res = await _surveyDialerSettingsService.ResetDialerParameters(companyId, projectId);
        if (!res)
            return NotFound();

        return NoContent();
    }
}