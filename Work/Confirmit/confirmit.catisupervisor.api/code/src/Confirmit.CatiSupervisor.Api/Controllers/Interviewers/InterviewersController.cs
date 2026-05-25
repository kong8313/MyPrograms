using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;
using MultimodeSupervisorService;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessInterviewersPolicy)]
    [Produces("application/json")]
    [Route("interviewers")]
    public class InterviewersController : ControllerBase
    {
        private readonly InterviewersQueries _interviewersQueries;
        private readonly AssignmentQueries _assignmentQueries;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly SurveysQueries _surveysQueries;
        private readonly ISupervisorService _supervisorService;
        private readonly IEdmModel _edmModel;

        public InterviewersController(
            InterviewersQueries interviewersQueries,
            AssignmentQueries assignmentQueries,
            ICallCentersProvider callCentersProvider,
            IUserInfoProvider userInfoProvider,
            SurveysQueries surveysQueries,
            ISupervisorService supervisorService,
            IEdmModel edmModel)
        {
            _interviewersQueries = interviewersQueries;
            _assignmentQueries = assignmentQueries;
            _callCentersProvider = callCentersProvider;
            _userInfoProvider = userInfoProvider;
            _surveysQueries = surveysQueries;
            _supervisorService = supervisorService;
            _edmModel = edmModel;
        }

        [HttpGet]
        public async Task<ActionResult<GetInterviewerModel[]>> GetAllInterviewers([FromQuery] string name)
        {
            var callCenter = await _callCentersProvider.GetCurrent();

            var interviewers = await _interviewersQueries.GetAllAsync(callCenter.Id, name);

            return Ok(interviewers.Select(x => new GetInterviewerModel(x)).ToArray());
        }
        
        [HttpGet("odata")]
        [ODataParams(MaxTop = 10000)]
        public async Task<ActionResult<ODataQueryResult<GetInterviewerModel>>> GetInterviewersWithOData(
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var callCenterId = (await _callCentersProvider.GetCurrent()).Id;
            var queryResult = _interviewersQueries.GetInterviewersListIQueryable(callCenterId);
            var filterResult = queryResult.ApplyQuery(Request, _edmModel);

            return Ok(filterResult);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetInterviewerModel>> GetInterviewer(int id)
        {
            var callCenter = await _callCentersProvider.GetCurrent();

            var interviewer = await _interviewersQueries.TryGetByIdAsync(callCenter.Id, id);

            return Ok(new GetInterviewerModel(interviewer));
        }

        [HttpPost]
        public async Task<ActionResult> CreateInterviewer([FromBody] CreateInterviewerModel interviewer)
        {
            var response = await _supervisorService.CreateOrUpdatePersonAsync(
                interviewer.CallCenterId, 0, interviewer.Name, interviewer.Description, interviewer.Password, interviewer.TaskChoiceMode,
                interviewer.AssignmentListMode, interviewer.Permissions, interviewer.ParentGroups,
                interviewer.AutoSurveyId, interviewer.CallGroupId ?? 0, interviewer.Location, interviewer.DialType,
                interviewer.AgentType, true);

            return CreatedAtAction(nameof(GetInterviewer), new { id = response.CreateOrUpdatePersonResult }, response.CreateOrUpdatePersonResult);
        }

        [HttpPost("update")]
        public async Task<ActionResult> UpdateInterviewer([FromBody] UpdateInterviewerModel interviewer)
        {
            var response = await _supervisorService.CreateOrUpdatePersonAsync(
                interviewer.CallCenterId, interviewer.Id, interviewer.Name, interviewer.Description, interviewer.Password, interviewer.TaskChoiceMode,
                interviewer.AssignmentListMode, interviewer.Permissions, interviewer.ParentGroups,
                interviewer.AutoSurveyId, interviewer.CallGroupId ?? 0, interviewer.Location, interviewer.DialType,
                interviewer.AgentType, true);

            return CreatedAtAction(nameof(GetInterviewer), new { id = response.CreateOrUpdatePersonResult }, response.CreateOrUpdatePersonResult);
        }

        [HttpGet("{personId}/assignments")]
        public async Task<ActionResult<Assignment[]>> GetAssignments([FromRoute] int personId)
        {
            var callCenter = await _callCentersProvider.GetCurrent();

            var person = await _interviewersQueries.TryGetByIdAsync(callCenter.Id, personId);

            if (person == null)
                return NotFound("Person not found");

            var assignments = await _assignmentQueries.GetInterviewerAssignmentsAsync(personId, _userInfoProvider.UserName, callCenter.Id);

            return Ok(assignments.Select(x => new Assignment(x)).ToArray());
        }

        [HttpPost("{personId}/assignments/surveys/{projectId}")]
        public async Task<ActionResult<Assignment[]>> CreateAssignment([FromRoute] int personId, [FromRoute] string projectId)
        {
            var callCenter = await _callCentersProvider.GetCurrent();

            var person = await _interviewersQueries.TryGetByIdAsync(callCenter.Id, personId);

            if (person == null)
                return NotFound("Person not found");

            var survey = await _surveysQueries.TryGetByProjectIdAsync(projectId, callCenter.Id);

            if (survey == null)
                return NotFound("Survey not found");

            await _assignmentQueries.AssignPersonToSurveyAsync(person, survey);

            return NoContent();
        }

        [HttpPost("{personId}/parentgroups")]
        public async Task<ActionResult<Assignment[]>> SetParentGroups([FromRoute] int personId, [FromBody] int[] groupsId)
        {
            var companyId = _userInfoProvider.CompanyId;
            await _interviewersQueries.SetParentGroups(companyId, personId, groupsId);

            return NoContent();
        }
    }
}
