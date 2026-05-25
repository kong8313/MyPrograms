using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys;

[ApiController]
[Produces("application/json")]
[Route("surveys/{projectId}")]
public class SurveyActivityController : ControllerBase
{
    private ITaskQueries _taskQueries;
    private SurveyService _surveyService;
    private IUserInfoProvider _userInfoProvider;

    public SurveyActivityController(ITaskQueries taskQueries, SurveyService surveyService, IUserInfoProvider userInfoProvider)
    {
        _taskQueries = taskQueries;
        _surveyService = surveyService;
        _userInfoProvider = userInfoProvider;
    }

    [HttpGet("activeinterviewers/count")]
    [Authorize(Policy = AuthorizePolicies.ReadProjectPolicy)]
    public async Task<ActionResult<int>> GetActiveInterviewersCount(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        var activeInterviewersCount = await _taskQueries.GetActiveInterviewersCountBySurvey(companyId, survey.Sid);

        return Ok(activeInterviewersCount);
    }
}