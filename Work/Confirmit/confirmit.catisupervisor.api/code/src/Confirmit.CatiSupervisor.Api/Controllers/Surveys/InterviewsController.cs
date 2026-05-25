using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.FilterModels;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.OData.Edm;
using System;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Produces("application/json")]
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
    [Route("surveys/{projectId}/interviews")]
    public class InterviewsController : ControllerBase
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly InterviewService _interviewService;
        private readonly CallManagementInterviewsService _callManagementInterviewsService;
        private readonly SurveysQueries _surveysQueries;
        private readonly IEdmModel _edmModel;

        public InterviewsController(IUserInfoProvider userInfoProvider,
            InterviewService interviewService,
            SurveysQueries surveysQueries,
            IEdmModel edmModel, CallManagementInterviewsService callManagementInterviewsService)
        {
            _userInfoProvider = userInfoProvider;
            _interviewService = interviewService;
            _surveysQueries = surveysQueries;
            _edmModel = edmModel;
            _callManagementInterviewsService = callManagementInterviewsService;
        }

        [HttpGet("{interviewId:int}")]
        public async Task<ActionResult<Interview>> GetInterview(string projectId, int interviewId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var interview = await _interviewService.GetInterview(companyId, projectId, interviewId);

            return Ok(interview);
        }

        [HttpGet("odata")]
        [ODataParams(MaxTop = 10000)]
        public async Task<ActionResult<ODataQueryResult<InterviewsListItemOdata>>> GetInterviewsWithOData(
            string projectId,
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var companyId = _userInfoProvider.CompanyId;
            var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
            if (survey == null)
                throw new ApiException(HttpStatusCode.NotFound, $"Survey with Id {projectId} not found");

            var queryResult = _interviewService.GetInterviewsIQueryable(companyId, survey.Sid);
            var filterResult = queryResult.ApplyQuery(Request, _edmModel);

            return Ok(filterResult);
        }

        [HttpGet("callManagement")]
        [ODataParams(MaxTop = 1000)]
        [SwaggerOData]
        [Obsolete("remove this endpoint when client updated to use endpoint from CallManagementController")]
        public async Task<ActionResult<ResourceCollection<CallManagementInterviewsListItem>>> GetInterviewsOld(
           string projectId,
           [FromServices] ODataQueryOptions<InterviewsListItemOdata> options,
           QueryType mode = QueryType.All,
           int? customFilter = null,
           InterviewsTimezoneSettings timezoneSettings = InterviewsTimezoneSettings.Local
           )
        {
            var data = await _callManagementInterviewsService.GetCallManagementInterviews(_userInfoProvider.CompanyId, projectId, mode, options, customFilter, timezoneSettings);

            return Ok(data);
        }

        [HttpGet("")]
        [Produces("application/json", "application/x-ndjson")]
        public async Task<ActionResult<ResourceCollection<InterviewsListItem>>> GetInterviews(
            string projectId,
            [FromHeader(Name = "Accept")] string responseMediaType = "",
            int pageSize = 100,
            int page = 1,
            [FromQuery] int[] extendedStatusId = null,
            [FromQuery] CallState[] callState = null,
            bool? scheduled = null,
            string assignedResourceName = null,
            string lastInterviewerName = null)
        {
            var companyId = _userInfoProvider.CompanyId;
            var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
            if (survey == null)
                throw new ApiException(HttpStatusCode.NotFound, $"Survey with Id {projectId} not found");

            var filter = new InterviewsFilterModel()
            {
                SurveyId = survey.Sid,
                AssignedResourceName = assignedResourceName,
                ExtendedStatusIds = extendedStatusId,
                LastInterviewerName = lastInterviewerName,
                CallStates = callState,
                Scheduled = scheduled
            };

            if (responseMediaType.Contains("application/x-ndjson"))
            {
                Response.ContentType = "application/x-ndjson";
                var enumerable = _interviewService.GetInterviewsStream(companyId, filter);

                return new StreamActionResult(enumerable.GetAsJson());
            }

            if (pageSize > 10000)
                throw new ApiException(HttpStatusCode.BadRequest, "The PageSize limit is 10000.");

            Response.ContentType = "application/json";
            var result = await _interviewService.GetInterviewsResourceCollection(companyId, pageSize, page, filter);
            return Ok(result);
        }

        [HttpGet("withShiftTypeCount")]
        public async Task<ActionResult<int>> GetNumberOfCallsWithNonDefaultShiftType(string projectId)
        {
            var numberOfCalls = await _interviewService.GetNumberOfCallsWithNonDefaultShiftType(_userInfoProvider.CompanyId, projectId);

            if (numberOfCalls == null)
            {
                return BadRequest("Specified survey doesn't exist.");
            }

            return Ok(numberOfCalls);
        }
    }
}