using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace Confirmit.CatiSupervisor.Api.Controllers.CallManagement;

[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
[Route("callmanagement/{projectId}/interviews")]
public class CallManagementController : ControllerBase
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly CallManagementInterviewsService _callManagementInterviewsService;

    public CallManagementController(IUserInfoProvider userInfoProvider, CallManagementInterviewsService callManagementInterviewsService)
    {
        _userInfoProvider = userInfoProvider;
        _callManagementInterviewsService = callManagementInterviewsService;
    }


    [HttpGet]
    [ODataParams(MaxTop = 1000)]
    [SwaggerOData]
    public async Task<ActionResult<ResourceCollection<CallManagementInterviewsListItem>>> GetInterviews(
        string projectId,
        [FromServices] ODataQueryOptions<InterviewsListItemOdata> options,
        QueryType mode = QueryType.All,
        int? customFilter = null,
        InterviewsTimezoneSettings timezoneSettings = InterviewsTimezoneSettings.Local)
    {
        var data = await _callManagementInterviewsService.GetCallManagementInterviews(
            _userInfoProvider.CompanyId, projectId, mode, options, customFilter, timezoneSettings);

        return Ok(data);
    }

    [HttpGet("{interviewId}")]
    public async Task<ActionResult<CallManagementInterview>> GetInterview(
        string projectId, int interviewId)
    {
        var interview = await _callManagementInterviewsService.GetCallManagementInterview(
            _userInfoProvider.CompanyId, projectId, interviewId);

        return interview != null ? Ok(interview) : NotFound();
    }
}