using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Controllers.CallManagement;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[ApiController]
[Produces("application/json")]
[Route("callmanagement/{projectId}")]
public class ShiftTypesController : ControllerBase
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly SurveyService _surveyService;
    private readonly SchedulingScriptService _schedulingScriptService;

    public ShiftTypesController(IUserInfoProvider userInfoProvider, SurveyService surveyService, SchedulingScriptService schedulingScriptService)
    {
        _userInfoProvider = userInfoProvider;
        _surveyService = surveyService;
        _schedulingScriptService = schedulingScriptService;
    }

    [HttpGet("shifttypes")]
    [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
    public async Task<ActionResult<List<ShiftTypeItem>>> GetSurveyShiftTypes(string projectId)
    {
        var survey = await _surveyService.TryGetSurvey(_userInfoProvider.CompanyId, projectId);

        var result = new List<ShiftTypeItem>
        {
            new ShiftTypeItem() { Id = (int)CallShiftType.None, Name = "[None]" },
            new ShiftTypeItem() { Id = (int)CallShiftType.AnyValid, Name = "[Any Valid]" }
        };

        var shiftTypes = await _schedulingScriptService.GetShiftTypes(_userInfoProvider.CompanyId, survey.ScheduleId);

        if (shiftTypes.Any())
        {
            result.AddRange(shiftTypes);
        }

        return Ok(result);
    }
}