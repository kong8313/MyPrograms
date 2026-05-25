using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.CallManagement;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[ApiController]
[Produces("application/json")]
[Route("callmanagement/{projectId}/samplestatussummary")]
public class SampleStatusSummaryController : ControllerBase
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly SampleStatusSummaryService _sampleStatusSummaryService;

    public SampleStatusSummaryController(IUserInfoProvider userInfoProvider, SampleStatusSummaryService sampleStatusSummaryService)
    {
        _userInfoProvider = userInfoProvider;
        _sampleStatusSummaryService = sampleStatusSummaryService;
    }

    [HttpGet("")]
    [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
    public async Task<ActionResult<IEnumerable<SampleStatusSummaryItem>>> GetSampleStatusSummary([FromRoute] string projectId, [FromQuery] int? filterId, [FromQuery] bool excludeFreshSample)
    {
        var companyId = _userInfoProvider.CompanyId;
        return Ok(await _sampleStatusSummaryService.GetSampleStatusSummary(companyId, projectId, filterId, excludeFreshSample));
    }
}