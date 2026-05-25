using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class SupervisorsController : ControllerBase
    {
        private readonly ToggleSettingsProvider _toggleSettingsProvider;
        private readonly SupervisorService _supervisorService;
        private readonly SupervisorAlertsService _supervisorAlertsService;

        public SupervisorsController(SupervisorService supervisorService, SupervisorAlertsService supervisorAlertsService, ToggleSettingsProvider toggleSettingsProvider)
        {
            _supervisorService = supervisorService;
            _supervisorAlertsService = supervisorAlertsService;
            _toggleSettingsProvider = toggleSettingsProvider;
        }

        [HttpPost("{supervisorName}/active")]
        public async Task<ActionResult> AddActiveSupervisor(string supervisorName, [FromQuery] int companyId)
        {
            await _supervisorService.AddActiveSupervisor(companyId, supervisorName);

            return Ok();
        }

        [HttpDelete("{supervisorName}/active")]
        public async Task<ActionResult> RemoveActiveSupervisor(string supervisorName, [FromQuery] int companyId)
        {
            await _supervisorService.RemoveActiveSupervisor(companyId, supervisorName);

            return Ok();
        }

        [HttpPost("active/alert")]
        public async Task<ActionResult> TriggerAlertForSupervisors([FromQuery] int companyId)
        {
            if (!_toggleSettingsProvider.EnableAlertsConfigurationByCompanyId(companyId))
            {
                return NoContent();
            }

            var activeSupervisors = await _supervisorService.GetActiveSupervisors(companyId);
            await _supervisorAlertsService.SendAlertsToSupervisors(companyId, activeSupervisors);

            return Ok();
        }
    }
}
