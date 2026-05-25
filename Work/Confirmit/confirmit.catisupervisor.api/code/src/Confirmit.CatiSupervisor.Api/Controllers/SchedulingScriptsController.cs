using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessSchedulingScriptPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class SchedulingScriptsController : ControllerBase
    {
        private readonly SchedulingScriptService _schedulingScriptService;
        private readonly ISupervisorService _supervisorService;

        public SchedulingScriptsController(
            SchedulingScriptService schedulingScriptService,
            ISupervisorService supervisorService)
        {
            _schedulingScriptService = schedulingScriptService;
            _supervisorService = supervisorService;
        }

        [HttpGet]
        public async Task<IEnumerable<SchedulingScript>> GetAll()
        {
            return await _schedulingScriptService.GetAll();
        }
        
        [HttpGet("{scheduleId}")]
        public async Task<SchedulingScript> GetSchedule([FromRoute] int scheduleId)
        {
            return await _schedulingScriptService.GetSchedule(scheduleId);
        }

        [HttpPost]
        public async Task<ActionResult> CreateSchedulingScript(CreateSchedulingScriptModel model)
        {
            var scheduleId = await _schedulingScriptService.Create(model);

            return CreatedAtAction(nameof(CreateSchedulingScript), new { id = scheduleId }, scheduleId);
        }

        [HttpGet("{scheduleId}/errors")]
        public async Task<IReadOnlyCollection<ScheduleError>> GetScheduleErrors([FromRoute] int scheduleId)
        {
            return await _schedulingScriptService.GetErrorsByScheduleId(scheduleId);
        }

        [HttpPost("{scheduleId}/launch")]
        public async Task<ActionResult> LaunchSchedulingScript([FromRoute] int scheduleId)
        {
            try
            {
                await _supervisorService.LaunchScheduleAsync(scheduleId);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }
    }
}