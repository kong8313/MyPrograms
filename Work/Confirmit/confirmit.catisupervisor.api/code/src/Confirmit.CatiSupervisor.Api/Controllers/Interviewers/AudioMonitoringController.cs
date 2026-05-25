using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using System;
using Microsoft.Extensions.Logging;
using MultimodeSupervisorService;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessAudioMonitoringPolicy)]
    [Route("interviewers/{interviewerId}/audiomonitoring")]
    [ApiController]
    public class AudioMonitoringController : ControllerBase
    {
        private readonly IAudioMonitoringService _audioMonitoringService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ILogger<AudioMonitoringController> _logger;

        public AudioMonitoringController(IAudioMonitoringService audioMonitoringService,
            ILogger<AudioMonitoringController> logger,
            IUserInfoProvider userInfoProvider)
        {
            _audioMonitoringService = audioMonitoringService;
            _userInfoProvider = userInfoProvider;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<AudioMonitoringStatus>> GetMonitoringStatus(int interviewerId)
        {
            if (interviewerId <= 0)
            {
                return BadRequest($"Incorrect interviewer id: {interviewerId}");
            }

            var companyId = _userInfoProvider.CompanyId;

            var result = await _audioMonitoringService.GetAudioMonitoringStatus(companyId, interviewerId);

            return Ok(result);
        }

        [HttpPost("mode")]
        public async Task<ActionResult> SetMonitorMode(int interviewerId, [FromQuery] MonitorMode mode)
        {
            if (interviewerId <= 0)
            {
                return BadRequest($"Incorrect interviewer id: {interviewerId}");
            }

            var companyId = _userInfoProvider.CompanyId;
            var supervisorName = _userInfoProvider.UserName;

            try
            {
                await _audioMonitoringService.SetAudioMonitoringMode(companyId, supervisorName, interviewerId, mode);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogInformation(ex.Message);
                return Conflict("AudioMonitoringNotPermitted");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return StatusCode(500, ex.Message);
            }

            return Ok();
        }

        [HttpPost]
        public async Task<ActionResult> StartAudioMonitoring(int interviewerId, [FromQuery] string telephoneNumber)
        {
            if (interviewerId <= 0)
            {
                return BadRequest($"Incorrect interviewer id: {interviewerId}");
            }

            if (string.IsNullOrEmpty(telephoneNumber))
            {
                return BadRequest("Telephone number could not be empty");
            }

            var companyId = _userInfoProvider.CompanyId;
            var supervisorName = _userInfoProvider.UserName;
            try
            {

                await _audioMonitoringService.StartAudioMonitoring(companyId, supervisorName, interviewerId, telephoneNumber);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogInformation(ex.Message);
                return Conflict("AudioMonitoringNotPermitted");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(500, ex.Message);
            }

            return Ok();
        }

        [HttpDelete]
        public async Task<ActionResult> StopAudioMonitoring(int interviewerId)
        {
            if (interviewerId <= 0)
            {
                return BadRequest($"Incorrect interviewer id: {interviewerId}");
            }

            var companyId = _userInfoProvider.CompanyId;
            var supervisorName = _userInfoProvider.UserName;

            try
            {
                await _audioMonitoringService.StopAudioMonitoring(companyId, supervisorName, interviewerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return StatusCode(500, ex.Message);
            }

            return Ok();
        }
    }
}
