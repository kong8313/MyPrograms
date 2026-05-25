using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiInterviewer.Api.Controllers;

[Authorize(Policy = "CatiInterviewerPolicy")]
[ApiController]
public class PerformanceMetricsController : BaseStateController
{
    private readonly IPerformanceMetricsService _performanceMetricsService;
    public PerformanceMetricsController(
        AuthService authService, 
        DispatcherFactory dispatcherFactory, 
        IPerformanceMetricsService performanceMetricsService) : base(authService, dispatcherFactory)
    {
        _performanceMetricsService = performanceMetricsService;
    }
    
    [Route("consoles/current/performancemetrics")]
    [HttpGet]
    [SwaggerResponse(200, "Ok, performance metrics.")]
    [LoggingScope]
    public async Task<ActionResult<InterviewerPerformanceMetrics>> GetInterviewAppointment([FromQuery] int? surveyId)
    {
        var state = await GetConsoleState();

        if (state == null)
            return Unauthorized();

        var metrics =
            await _performanceMetricsService.GetInterviewerPerformanceMetrics(state.Person.CompanyId, state.Person.Id,
                surveyId);

        return Ok(metrics);
    }
}