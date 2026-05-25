using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using ManagementMultimodeInstance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ManagementService = Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.ManagementService;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Route("service/surveys/{projectId}/interviews")]
    [Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
    [Produces("application/json")]
    [ApiController]
    public class TrustedInterviewsController : ControllerBase
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly InterviewService _interviewService;
        private readonly UrlSettingsProvider _urlSettingsProvider;
        private readonly DialingAttemptsService _dialingAttemptsService;
        private readonly ILogger<TrustedInterviewsController> _logger;

        public TrustedInterviewsController(
            IUserInfoProvider userInfoProvider,
            InterviewService interviewService,
            IOptions<UrlSettingsProvider> urlSettings,
            ILogger<TrustedInterviewsController> logger, 
            DialingAttemptsService dialingAttemptsService)
        {
            _userInfoProvider = userInfoProvider;
            _interviewService = interviewService;
            _urlSettingsProvider = urlSettings.Value;
            _logger = logger;
            _dialingAttemptsService = dialingAttemptsService;
        }

        [HttpGet("{interviewId:int}")]
        public async Task<ActionResult<Interview>> GetInterview([FromRoute]string projectId, [FromRoute]int interviewId)
        {
            var interview = await _interviewService.GetInterview(_userInfoProvider.CompanyId, projectId, interviewId);

            return Ok(interview);
        }
        
        [HttpGet("{interviewId:int}/dialingattempts")]
        public async Task<ActionResult<IEnumerable<CatiDialingAttempt>>> GetInterviewDialingAttempts([FromRoute]string projectId, [FromRoute]int interviewId)
        {
            var dialingAttempts = await _dialingAttemptsService.GetDialingAttempts(_userInfoProvider.CompanyId, projectId, interviewId);

            return Ok(dialingAttempts);
        }
        
        /// <summary>
        /// Starts open-end or sectional audio recording of the interview.
        /// </summary>
        /// <param name="projectId">The project ID (pXXXXXXX)</param>
        /// <param name="interviewId">The interview ID</param>
        /// <param name="label">The label. It will be included in the name of the recorded audio file.</param>
        /// <remarks>It should work both if whole interview recording is enabled or not.
        /// If whole interview recording if in process when this method is called - it will be automatically paused.</remarks>
        [HttpPost("{interviewId:int}/voicerecording")]
        public async Task<ActionResult> StartVoiceRecording(
            [FromRoute] string projectId, [FromRoute] int interviewId, [FromQuery] string label)
        {
            var managementService = new ManagementService(_userInfoProvider.CompanyId, _urlSettingsProvider.ClusterSuffix);
            await managementService.StartRecording(projectId, interviewId, label);
            
            return Ok();
        }
        
        /// <summary>
        /// Stops interview recording
        /// </summary>
        /// <param name="projectId">The project ID (pXXXXXXX)</param>
        /// <param name="interviewId">Interview ID</param>
        /// <param name="stopRecordingMode">StopRecordingMode: stop whole interview recording (WholeInterview),
        /// sectional (Sectional) or both (Both)</param>
        /// <returns></returns>
        [HttpDelete("{interviewId:int}/voicerecording")]
        public async Task<ActionResult> StopVoiceRecording(
            [FromRoute] string projectId, [FromRoute] int interviewId, [FromQuery] string stopRecordingMode)
        {
            var managementService = new ManagementService(_userInfoProvider.CompanyId, _urlSettingsProvider.ClusterSuffix);
            await managementService.StopRecording(projectId, interviewId, stopRecordingMode);
            
            return Ok();
        }

        [HttpPost("{respondentId:int}")]
        public async Task<ActionResult> AddInterview(
            [FromRoute] string projectId, [FromRoute] int respondentId, [FromQuery] int its)
        {
            var managementService = new ManagementService(_userInfoProvider.CompanyId, _urlSettingsProvider.ClusterSuffix);
            await managementService.AddRespondent(projectId, respondentId, its);

            return Ok();
        }

        [HttpPost("{interviewId:int}/history")]
        public async Task<ActionResult> SendProductivityReportData([FromRoute] string projectId, 
            [FromQuery] int interviewerId, [FromRoute] int interviewId, [FromQuery] string status,
            [FromQuery] int currentDuration, [FromQuery] DateTime interviewEnd, [FromQuery] string respondentName,
            [FromQuery] string telephoneNumber, [FromQuery] int lastChannelId)
        {
            var managementService = new ManagementService(_userInfoProvider.CompanyId, _urlSettingsProvider.ClusterSuffix);
            await managementService.SaveInterviewHistoryAndControlData(projectId, interviewerId, interviewId, status,
                currentDuration, interviewEnd, respondentName, telephoneNumber, lastChannelId);

            return Ok();
        }
    }
}
