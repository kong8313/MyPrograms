using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.CallManagement;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[ApiController]
[Produces("application/json")]
[Route("callmanagement/views")]
public class CallManagementViewsController : ControllerBase
{
    private readonly ISupervisorSettingsManager _supervisorSettingsManager;

    public CallManagementViewsController(ISupervisorSettingsManager supervisorSettingsManager)
    {
        _supervisorSettingsManager = supervisorSettingsManager;
    }

    [HttpGet]
    public async Task<ActionResult<List<CallManagementView>>> GetCallManagementViews()
    {
        var bvCustomViews = await _supervisorSettingsManager.GetCallManagementViews();
        var customViews = bvCustomViews.Views.Select(v => new CallManagementView(v)).ToList();

        return Ok(customViews);
    }

    [HttpPost]
    public async Task<ActionResult<BvCallManagementViews>> AddCallManagementView([FromBody] CallManagementView view)
    {
        await _supervisorSettingsManager.AddCallManagementView(view.ConvertToDbModel());

        return NoContent();
    }

    [HttpPut("{viewName}")]
    public async Task<ActionResult<BvCallManagementViews>> UpdateCallManagementView([FromRoute] string viewName, [FromBody] CallManagementView view)
    {
        await _supervisorSettingsManager.UpdateCallManagementView(viewName, view.ConvertToDbModel());

        return NoContent();
    }

    [HttpDelete("{viewName}")]
    public async Task<ActionResult<BvCallManagementViews>> DeleteCallManagementView([FromRoute] string viewName)
    {
        await _supervisorSettingsManager.DeleteCallManagementView(viewName);

        return NoContent();
    }
}