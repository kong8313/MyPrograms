using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Route("activeinterviewersessions")]
    [ApiController]
    public class ActiveInterviewerSessionsController : ControllerBase
    {
        private readonly ISupervisorService _supervisorService;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ITaskQueries _tasksQueries;
        private readonly SurveysQueries _surveysQueries;
        
        public ActiveInterviewerSessionsController(
            ISupervisorService supervisorService,
            InterviewersQueries interviewersQueries,
            ICallCentersProvider callCentersProvider,
            IUserInfoProvider userInfoProvider,
            ITaskQueries tasksQueries,
            SurveysQueries surveysQueries)
        {
            _supervisorService = supervisorService;
            _interviewersQueries = interviewersQueries;
            _callCentersProvider = callCentersProvider;
            _userInfoProvider = userInfoProvider;
            _tasksQueries = tasksQueries;
            _surveysQueries = surveysQueries;
        }

        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        [Authorize(Policy = AuthorizePolicies.SystemAdministratePolicy)]
        [HttpDelete("{interviewerId}")]
        public async Task<IActionResult> TerminateTaskByPerson(int interviewerId)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var interviewer = await _interviewersQueries.TryGetByIdAsync(callCenter.Id, interviewerId);

            if (interviewer == null)
                return NotFound();

            await _supervisorService.TerminateTaskByPersonAsync(interviewer.Sid, null);

            return NoContent();
        }
        
        [Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
        [HttpGet("")]
        public async Task<ActionResult<ActiveInterviewerSession>> GetActiveInterviewerSession([FromQuery] int interviewerId)
        {
            var interviewer = await _interviewersQueries.GetByIdAsync(interviewerId);
            var task = await _tasksQueries.GetByPerson(_userInfoProvider.CompanyId, interviewerId);
            if (interviewer == null || task == null)
            {
                return NotFound();
            }

            var projectId = await _surveysQueries.GetProjectIdById(_userInfoProvider.CompanyId, task.SurveySid);

            return Ok(new ActiveInterviewerSession(interviewer, task, projectId));
        }
    }
}