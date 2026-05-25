using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
    [Route("interviewers/{interviewerId}/monitoring")]
    [ApiController]
    public class MonitoringController : ControllerBase
    {
        private readonly IMonitoringService _monitoringService;
        private readonly ILogger<MonitoringController> _logger;
        
        public MonitoringController(IMonitoringService monitoringService, ILogger<MonitoringController> logger)
        {
            _monitoringService = monitoringService;
            _logger = logger;
        }

        [HttpPost("")]
        public async Task<ActionResult> StartMonitoring(int interviewerId, [FromQuery] int companyId, [FromQuery] string supervisorName)
        {
            if (interviewerId <= 0)
            {
                return BadRequest($"Incorrect interviewer id: {interviewerId}");
            }
            
            if (string.IsNullOrEmpty(supervisorName))
            {
                return BadRequest("Supervisor name could not be empty");
            }

            var result = await _monitoringService.StartMonitoring(companyId, interviewerId, supervisorName);

            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                _logger.LogInformation(result.ErrorMessage); 
                return Conflict(result.ErrorMessage);
            }

            return Ok(result.MonitoringSessionId.ToString());
        }

        [HttpGet("{monitoringSessionId}")]
        public async Task<ActionResult> GetMonitoringData(int interviewerId, string monitoringSessionId, [FromQuery] int companyId)
        {
            var result = await _monitoringService.GetMonitoringData(companyId, interviewerId, monitoringSessionId);

            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                _logger.LogWarning(result.ErrorMessage);
                return BadRequest(result.ErrorMessage);
            }

            return Ok(result);
        }

        [HttpDelete("{monitoringSessionId}")]
        public async Task<ActionResult> StopMonitoring(int interviewerId, string monitoringSessionId, [FromQuery] int companyId)
        {
            if (interviewerId <= 0)
            {
                return BadRequest($"Incorrect interviewer id: {interviewerId}");
            }

            await _monitoringService.StopMonitoring(companyId, interviewerId, monitoringSessionId);

            return Ok();
        }

        [HttpPost("survey/{projectId}")]
        public async Task<ActionResult> EnableLiveMonitoring(
            [FromRoute] int interviewerId, [FromRoute] string projectId, [FromQuery] int companyId)
        {
            if (interviewerId <= 0)
            {
                return BadRequest($"Incorrect interviewer id: {interviewerId}");
            }
            
            if (string.IsNullOrEmpty(projectId))
            {
                return BadRequest("Project ID could not be empty");
            }
            
            await _monitoringService.EnableLiveMonitoring(companyId, interviewerId, projectId);

            return Ok();
        }
    }
}
