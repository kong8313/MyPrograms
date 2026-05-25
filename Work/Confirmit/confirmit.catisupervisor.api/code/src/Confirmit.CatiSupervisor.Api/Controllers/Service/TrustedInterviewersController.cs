using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Route("service/interviewers")]
    [Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
    [ApiController]
    public class TrustedInterviewersController : ControllerBase
    {
        private readonly InterviewersQueries _interviewersQueries;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly PersonGroupService _personGroupService;
        private readonly ITaskQueries _taskQueries;
        private readonly InterviewerActivityLogService _interviewerActivityLogService;
        
        public TrustedInterviewersController(
            InterviewersQueries interviewersQueries, 
            IUserInfoProvider userInfoProvider,
            PersonGroupService personGroupService,
            ITaskQueries taskQueries,
            InterviewerActivityLogService interviewerActivityLogService)
        {
            _interviewersQueries = interviewersQueries;
            _userInfoProvider = userInfoProvider;
            _personGroupService = personGroupService;
            _taskQueries = taskQueries;
            _interviewerActivityLogService = interviewerActivityLogService;
        }

        [HttpGet("{id:int}/parentgroups")]
        public async Task<ActionResult<string[]>> GetParentGroups([FromRoute]int id)
        {
            var parentGroupIds = await _interviewersQueries.GetParentGroups(_userInfoProvider.CompanyId, id);
            var groups = (await _personGroupService.GetAll()).Where(x=>parentGroupIds.Contains(x.Id));
            return Ok(groups.Select(x => x.Name));
        }

        [HttpPut("{id:int}/activequestion")]
        public async Task<ActionResult> UpdateActiveQuestion(
            [FromRoute] int id, [FromQuery] string projectId, [FromQuery] string questionId)
        {
            var activityEvent = new InterviewerActivityEvent(_userInfoProvider.CompanyId, id);

            await _taskQueries.UpdateActiveQuestion(_userInfoProvider.CompanyId, projectId, id, questionId, DateTime.UtcNow);

            if (activityEvent.Duration >= TimeSpan.FromSeconds(1))
            {
                await _interviewerActivityLogService.SaveAsync(activityEvent);
            }

            return Ok();
        }
    }
}
