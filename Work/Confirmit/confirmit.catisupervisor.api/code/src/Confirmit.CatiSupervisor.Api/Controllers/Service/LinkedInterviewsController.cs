using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers;

[Route("service/linkedinterview")]
[Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
[ApiController]
public class LinkedInterviewsController : ControllerBase
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly InterviewService _interviewService;
        
    public LinkedInterviewsController(
        IUserInfoProvider userInfoProvider,
        InterviewService interviewService)
    {
        _userInfoProvider = userInfoProvider;
        _interviewService = interviewService;
    }
    
    [HttpGet("")]
    public async Task<ActionResult<CatiInterview[]>> GetLinkedInterviews([FromQuery]int interviewerId)
    {
        var result = await _interviewService.GetLinkedInterviews(_userInfoProvider.CompanyId, interviewerId);

        return Ok(result);
    }
    
    [HttpPost("nexttoprevious")]
    public async Task<ActionResult<bool>> SetNextLinkedInterviewToPrevious([FromQuery] int interviewerId)
    {
        await _interviewService.SetNextLinkedInterviewToPrevious(_userInfoProvider.CompanyId, interviewerId);

        return NoContent();
    }
    
    [HttpPost("next")]
    public async Task<ActionResult<bool>> SetNextLinkedInterview(
        [FromQuery] string projectId, [FromQuery] int interviewId, [FromQuery] int interviewerId)
    {
        await _interviewService.SetNextLinkedInterview(_userInfoProvider.CompanyId, projectId, interviewId, interviewerId);

        return NoContent();
    }
}