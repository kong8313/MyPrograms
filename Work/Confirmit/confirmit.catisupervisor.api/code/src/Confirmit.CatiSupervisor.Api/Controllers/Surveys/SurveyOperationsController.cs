using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.SurveyOperations;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys
{
    [ApiController]
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
    [Route("surveys/{projectId}")]
    public class SurveyOperationsController : ControllerBase
    {
        private readonly SurveyOperationsService _surveyOperationsService;
        private readonly SurveyService _surveyService;

        public SurveyOperationsController(
            SurveyOperationsService surveyOperationsService,
            SurveyService surveyService)
        {
            _surveyOperationsService = surveyOperationsService;
            _surveyService = surveyService;
        }
        
        [HttpPost("rereadsurveyreplicateddata")]
        public async Task<IActionResult> RereadSurveyReplicatedData(string projectId, [FromBody] RereadSurveyReplicatedDataParametersModel parameters)
        {
            var survey = await _surveyService.TryGet(projectId);
            if (survey == null)
            {
                return BadRequest($"Survey with id {projectId} has not been found.");
            }

            var asyncOperation = await _surveyOperationsService.RereadSurveyReplicatedData(survey, parameters.Reason);

            return Ok(asyncOperation);
        }
    }
}
