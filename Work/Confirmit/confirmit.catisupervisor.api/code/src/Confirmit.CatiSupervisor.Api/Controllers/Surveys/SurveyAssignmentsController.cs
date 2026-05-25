using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Microsoft.OData.Edm;
using Confirmit.SurveyDesign.Model;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.NetCore.Rest.Resource;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys
{
    [ApiController]
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [Route("surveys/{projectId}/assignments")]
    public class SurveyAssignmentsController : ControllerBase
    {
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly SurveyAssignmentService _surveyAssignmentService;
        private readonly SurveyService _surveyService;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly PersonGroupQueries _personGroupQueries;
        private readonly IEdmModel _edmModel;

        public SurveyAssignmentsController(
            ICallCentersProvider callCentersProvider,
            SurveyAssignmentService surveyAssignmentService,
            SurveyService surveyService,
            InterviewersQueries interviewersQueries,
            PersonGroupQueries personGroupQueries,
            IEdmModel edmModel)
        {
            _callCentersProvider = callCentersProvider;
            _surveyAssignmentService = surveyAssignmentService;
            _surveyService = surveyService;
            _interviewersQueries = interviewersQueries;
            _personGroupQueries = personGroupQueries;
            _edmModel = edmModel;
        }

        [HttpGet]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        [ODataParams(MaxTop = 10000)]
        public async Task<ActionResult<ODataQueryResult<SurveyAssignmentListItem>>> GetAssignments([FromRoute] string projectId,
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var assignments = await _surveyAssignmentService.GetSurveyAssignmentsAsync(projectId, callCenter.Id);

            var applyQueryResult = assignments.ApplyQuery(Request, _edmModel);

            return Ok(applyQueryResult);
        }

        /// <summary>
        /// Method to prepare assignment items based on a list of person or group names.
        /// For each name, the method checks if the person or group exists and creates an 
        /// <see cref="AssignmentItem"/> 
        /// </summary>
        /// <param name="personOrGroupNames">
        /// A list of person or group names to be checked.
        /// </param>
        /// <returns>
        /// A list of <see cref="AssignmentItem"/> objects
        /// </returns>
        [HttpPost("/surveys/assignments/items")]
        public async Task<ActionResult> PrepareToAssign([FromBody] List<AssignmentItem> personOrGroupNames)
        {
            var uniqValuesList = personOrGroupNames.DistinctBy(p => new { p.Type, Name = p.Name.ToLower() }).ToList();

            if (personOrGroupNames.Count > uniqValuesList.Count)
                return BadRequest("List of items has duplicates.");

            var callCenter = await _callCentersProvider.GetCurrent();
            var assignmentItems = await _surveyAssignmentService.GetAssignmentItems(personOrGroupNames, callCenter.Id);

            List<AssignmentItem> distinctassignmentItems = assignmentItems.DistinctBy(p => new { p.Id, p.Name, p.Type }).ToList();

            return Ok(distinctassignmentItems);
        }

        [HttpPost]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<ActionResult> AddAssignments([FromRoute] string projectId, [FromBody] List<int> personOrGroupIds)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            await _surveyAssignmentService.AssignResourcesToSurvey(projectId, personOrGroupIds, callCenter.Id);
            return Ok();
        }
        /// <summary>
        /// Method to remove assignments for the AssignmentLevel.Survey level and clear all assignments
        /// To remove assignments for the AssignmentLevel.Call level, 
        /// use <see cref="Confirmit.CatiSupervisor.Api.Controllers.Surveys.SurveyAssignmentsController.RemoveAssignmentsFromCall"/>.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="personOrGroupIds">
        /// If the personOrGroupIds list is empty, all types of assignments will be removed.
        /// If the list contains elements, assignments will only be removed for the AssignmentLevel.Survey level.
        /// </param>
        /// <returns>The created <see cref="NoContentResult"/> object for the response.</returns>
        [HttpDelete]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<ActionResult> RemoveAssignmentsFromSurvey([FromRoute] string projectId, [FromBody] List<int> personOrGroupIds)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            if (personOrGroupIds == null || !personOrGroupIds.Any())
            {
                await _surveyAssignmentService.ClearAssignments(projectId, callCenter.Id);
            }
            else
            {
                await _surveyAssignmentService.DeassignResourcesFromSurvey(projectId, personOrGroupIds, callCenter.Id);
            }
            return NoContent();
        }

        [HttpPatch]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<ActionResult> ReplaceAssignments([FromRoute] string projectId, [FromBody] List<int> personOrGroupIds, bool surveyAssignmentsOnly = false)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            await _surveyAssignmentService.ClearAssignments(projectId, callCenter.Id, surveyAssignmentsOnly);
            await _surveyAssignmentService.AssignResourcesToSurvey(projectId, personOrGroupIds, callCenter.Id);
            return NoContent();
        }
        /// <summary>
        /// Method to remove assignments for the AssignmentLevel.Call level
        /// To remove all assignments or assignments for the AssignmentLevel.Survey level, 
        /// use <see cref="Confirmit.CatiSupervisor.Api.Controllers.Surveys.SurveyAssignmentsController.RemoveAssignmentsFromSurvey"/>.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="personOrGroupIds"></param>
        /// <returns>The created <see cref="NoContentResult"/> object for the response.</returns>
        [HttpDelete("/surveys/{projectId}/callassignments")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<ActionResult> RemoveAssignmentsFromCall([FromRoute] string projectId, [FromBody] List<int> personOrGroupIds)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            await _surveyAssignmentService.DeassignResourcesFromSurveyCalls(projectId, personOrGroupIds, callCenter.Id);
            return NoContent();
        }

        [HttpGet("/surveys/{projectId}/notAssignedInterviewers")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<ActionResult<ODataQueryResult<InterviewersListItem>>> GetNotAssignedInterviewers(
            string projectId,
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var callCenterId = (await _callCentersProvider.GetCurrent()).Id;
            var surveyId = (await _surveyService.TryGet(projectId)).Sid;
            var queryResult = _interviewersQueries.GetNotAssignedInterviewers(surveyId, callCenterId);
            var filterResult = queryResult.ApplyQuery(Request, _edmModel);

            return Ok(filterResult);
        }

        [HttpGet("/surveys/{projectId}/notAssignedGroups")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<ActionResult<ODataQueryResult<PersonGroupInfo>>> GetNotAssignedGroups(
            string projectId,
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var callCenterId = (await _callCentersProvider.GetCurrent()).Id;
            var surveyId = (await _surveyService.TryGet(projectId)).Sid;
            var queryResult = _personGroupQueries.GetNotAssignedGroups(surveyId, callCenterId);
            var filterResult = queryResult.ApplyQuery(Request, _edmModel);

            return Ok(filterResult);
        }
    }
}
