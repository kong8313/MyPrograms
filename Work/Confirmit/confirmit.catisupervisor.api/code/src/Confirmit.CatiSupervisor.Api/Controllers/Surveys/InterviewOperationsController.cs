using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys
{
    [ApiController]
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
    [Route("surveys/{projectId}/interviews")]
    public class InterviewOperationsController : ControllerBase
    {
        private readonly CallManagementOperationsService _callManagementOperationsService;
        private readonly ITimezoneService _timezoneService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly SurveyService _surveyService;

        public InterviewOperationsController(CallManagementOperationsService callManagementOperationsService,
            SurveyService surveyService,
            ITimezoneService timezoneService, IUserInfoProvider userInfoProvider)
        {
            _callManagementOperationsService = callManagementOperationsService;
            _timezoneService = timezoneService;
            _userInfoProvider = userInfoProvider;
            _surveyService = surveyService;
        }

        [HttpPost("moveandreschedule/selected")]
        public async Task<IActionResult> MoveAndRescheduleSelected(string projectId,
            [FromBody] MoveAndRescheduleSelectedRequestParameters parameters)
        {
            var survey = await _surveyService.TryGet(projectId);
            if (survey == null)
            {
                return BadRequest($"Survey with id {projectId} has not been found.");
            }

            var asyncOperation = await _callManagementOperationsService.EnqueueMoveAndReschedule(survey,
                new SelectedBatchParameters(parameters.Ids), parameters.StateId, parameters.Appointment);
            return Ok(asyncOperation);
        }

        [HttpPost("moveandreschedule/filtered")]
        public async Task<IActionResult> MoveAndRescheduleFiltered(string projectId,
            [FromBody] MoveAndRescheduleFilteredRequestParameters parameters)
        {
            var survey = await _surveyService.TryGet(projectId);
            if (survey == null)
            {
                return BadRequest($"Survey with id {projectId} has not been found.");
            }

            var timezoneId = parameters.TimezoneId ??
                             await _timezoneService.GetDefaultCallCenterTimezoneId(_userInfoProvider.CompanyId);

            var asyncOperation = await _callManagementOperationsService.EnqueueMoveAndReschedule(survey,
                new FilteredBatchParameters(survey.Sid, parameters.FilterId ?? 0, timezoneId,
                    parameters.SelectedCallState, parameters.SearchParams), parameters.StateId, parameters.Appointment);
            return Ok(asyncOperation);
        }
        
    }
}