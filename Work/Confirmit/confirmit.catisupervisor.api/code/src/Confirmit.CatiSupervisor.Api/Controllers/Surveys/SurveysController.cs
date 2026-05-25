using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.ProjectAuthorization;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;
using MultimodeSupervisorService;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class SurveysController : ControllerBase
    {
        private readonly ISupervisorService _supervisorService;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly SurveysQueries _surveysQueries;
        private readonly SurveyService _surveyService;
        private readonly IEdmModel _edmModel;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ErrorResultsProvider _errorResultsProvider;

            
        public SurveysController(
            ISupervisorService supervisorService,
            ICallCentersProvider callCentersProvider,
            SurveysQueries surveysQueries,
            SurveyService surveyService,
            IEdmModel edmModel,
            IUserInfoProvider userInfoProvider,
            ErrorResultsProvider errorResultsProvider)
        {
            _supervisorService = supervisorService;
            _callCentersProvider = callCentersProvider;
            _surveysQueries = surveysQueries;
            _surveyService = surveyService;
            _edmModel = edmModel;
            _userInfoProvider = userInfoProvider;
            _errorResultsProvider = errorResultsProvider;
        }

        [HttpGet("")]
        [ODataParams(MaxTop = 100)]
        public async Task<ActionResult<ODataQueryResult<SurveysListItem>>> GetSurveysList(
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var queryResult = await _surveyService.GetSurveysList();
            var filterResult = queryResult.ApplyQuery(Request, _edmModel);

            return Ok(filterResult);
        }

        [HttpGet("recent")]
        public async Task<List<BvSpUserSurveyListGetEntity>> GetRecent()
        {
            return await _surveyService.GetRecentSurveys();
        }

        [HttpGet("{projectId}")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<ActionResult<SurveyWithAggregatedData>> Get(string projectId)
        {
            var survey = await _surveyService.GetSurveyWithAggregatedData(_userInfoProvider.CompanyId, _userInfoProvider.UserName, projectId);

            return Ok(survey);
        }
        
        [HttpPatch("{projectId}")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<IActionResult> Patch(string projectId, [FromBody] PatchSurvey data)
        {
            var error = _surveyService.ValidateSurveyAsync(data);

            if (error != null)
                return BadRequest(error);

            var survey = await _surveyService.PatchAsync(projectId, data);

            if (survey == null)
                return NotFound();

            return Ok();
        }

        [HttpPut("{projectId}/dialingmode")]
        [Authorize(ProjectPermissionPolicy.Write)]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<IActionResult> PutSurveyDialingMode(string projectId, [FromBody] DialingModeData data)
        {
            if (data.DialingMode == DialingMode.Undefined)
                return BadRequest("DialingMode should be specified");
            
            var survey = await _surveyService.UpdateSurveyDialingMode(projectId, data);

            if (survey == null)
                return NotFound();

            return Ok();
        }

        [HttpPut("{projectId}")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<IActionResult> Update(string projectId, [FromBody] UpdateSurvey data)
        {
            var error = await _surveyService.ValidateSurveyAsync(data);

            if (error != null)
                return BadRequest(error);

            var survey = await _surveyService.UpdateAsync(projectId, data);

            if (survey == null)
                return NotFound();

            return Ok(new Survey(survey));
        }

        [HttpPut("{projectId}/open")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<IActionResult> OpenSurvey([FromRoute] string projectId, bool ignoreLockState = false)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var survey = await _surveysQueries.TryGetByProjectIdAsync(projectId, callCenter.Id);

            if (survey == null)
                return NotFound();
            
            if (!ignoreLockState && survey.IsStateLocked)
            {
                return StatusCode((int)HttpStatusCode.Locked, "Survey is locked and cannot be modified.");
            }
            
            try
            {
                await _supervisorService.OpenSurveyAsync(survey.Sid);

                return NoContent();
            }
            catch (FaultException<DialerStartCampaignExceptionDetails> ex)
            {
                return Ok(_errorResultsProvider.FiledOnDialer(ex.Detail.Dialers));
            }
        }

        [HttpDelete("{projectId}/open")]
        [Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
        public async Task<IActionResult> CloseSurvey([FromRoute] string projectId, bool force = false, bool ignoreLockState = false)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var survey = await _surveysQueries.TryGetByProjectIdAsync(projectId, callCenter.Id);

            if (survey == null)
                return NotFound();

            if (!ignoreLockState && survey.IsStateLocked)
            {
                return StatusCode((int)HttpStatusCode.Locked, "Survey is locked and cannot be modified.");
            }
            
            if (force)
                await _supervisorService.ShutdownSurveyAsync(survey.Sid);
            else
                await _supervisorService.CloseSurveyAsync(survey.Sid);

            return NoContent();
        }
        
        [HttpPut("{projectId}/lock")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        public async Task<IActionResult> LockSurvey([FromRoute] string projectId)
        {
            await _surveyService.TryGetSurvey(_userInfoProvider.CompanyId, projectId);

            await _surveysQueries.UpdateSurveyLockedStateAsync(projectId, true);

            return NoContent();
        }
        
        [HttpDelete("{projectId}/lock")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        public async Task<IActionResult> UnlockSurvey([FromRoute] string projectId)
        {
            await _surveyService.TryGetSurvey(_userInfoProvider.CompanyId, projectId);

            await _surveysQueries.UpdateSurveyLockedStateAsync(projectId, false);

            return NoContent();
        }
    }
}