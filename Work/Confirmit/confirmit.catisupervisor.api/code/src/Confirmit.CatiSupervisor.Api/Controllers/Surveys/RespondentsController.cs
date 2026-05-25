using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Respondent;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [ApiController]
    public class RespondentsController : ControllerBase
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly RespondentsSynchronizationService _respondentsSynchronizationService;
        private readonly UrlSettingsProvider _urlSettingsProvider;

        public RespondentsController(
            IUserInfoProvider userInfoProvider,
            RespondentsSynchronizationService respondentsSynchronizationService,
            IOptions<UrlSettingsProvider> urlSettings)
        {
            _userInfoProvider = userInfoProvider;
            _respondentsSynchronizationService = respondentsSynchronizationService;
            _urlSettingsProvider = urlSettings.Value;
        }

        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        [Route("surveys/{projectId}/respondents")]
        [HttpPost]
        public async Task<IActionResult> AddRespondent([FromRoute] string projectId, [FromBody] Respondent respondent)
        {
            var managementService = new ManagementService(_userInfoProvider.CompanyId, _urlSettingsProvider.ClusterSuffix);
            try
            {
                await managementService.AddRespondent(projectId, respondent.RespondentId, respondent.Its);
            }
            catch (System.TimeoutException e)
            {
                await Task.Delay(1000);
                await managementService.AddRespondent(projectId, respondent.RespondentId, respondent.Its);
            }
            return Ok(true);
        }

        [HttpGet("surveys/{projectId}/respondents/synchronization")]
        public async Task<IActionResult> GetSynchronizationStatus([FromRoute] string projectId)
        {
            var state = await _respondentsSynchronizationService.GetSynchronizationStatus(projectId);
            return Ok(state);
        }

        [HttpPost("surveys/{projectId}/respondents/synchronization")]
        public async Task<IActionResult> SynchronizeRespondents([FromRoute] string projectId)
        {
            var asyncOperation = await _respondentsSynchronizationService.SynchronizeRespondents(projectId);
            return Ok(asyncOperation);
        }
    }
}
