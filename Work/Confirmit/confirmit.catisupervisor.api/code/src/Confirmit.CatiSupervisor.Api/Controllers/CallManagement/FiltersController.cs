using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.CallManagement;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[ApiController]
[Produces("application/json")]
[Route("callmanagement/{projectId}/filters")]
public class FiltersController : ControllerBase
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly FiltersService _filtersService;

    public FiltersController(IUserInfoProvider userInfoProvider, FiltersService filtersService)
    {
        _userInfoProvider = userInfoProvider;
        _filtersService = filtersService;
    }

    [HttpGet("")]
    public async Task<ActionResult<IEnumerable<FiltersListItem>>> GetFilters(
        string projectId,
        [FromQuery] bool includeSiteWide,
        [FromQuery] QueryType? mode = null)
    {
        var companyId = _userInfoProvider.CompanyId;

        var filters = await _filtersService.GetFilters(companyId, projectId, includeSiteWide, mode);
        return Ok(filters);
    }
}
