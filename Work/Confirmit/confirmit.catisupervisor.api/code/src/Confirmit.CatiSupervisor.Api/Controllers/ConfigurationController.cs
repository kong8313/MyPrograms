using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class ConfigurationController : ControllerBase
    {
        private readonly IConfigurationProvider _configurationProvider;
        private readonly ILogger<ConfigurationController> _logger;
        private readonly ICompaniesProvider _companiesProvider;
        private readonly ActivityLogService _activityLogService;
        private readonly ISurveyPermissionManager _surveyPermissionManager;
        private readonly ISupervisorSettingsManager _supervisorSettingsManager;
        private readonly ICompanyInstanceManager _companyInstanceManager;
        private readonly IvrConfigurationService _ivrConfigurationService;
        private readonly CallHistoryCustomFieldsService _callHistoryCustomFieldsService;

        public ConfigurationController(
            IConfigurationProvider configurationProvider,
            ILogger<ConfigurationController> logger,
            ICompaniesProvider companiesProvider,
            ActivityLogService activityLogService,
            ISurveyPermissionManager surveyPermissionManager,
            ISupervisorSettingsManager supervisorSettingsManager,
            ICompanyInstanceManager companyInstanceManager,
            IvrConfigurationService ivrConfigurationService,
            CallHistoryCustomFieldsService callHistoryCustomFieldsService)
        {
            _configurationProvider = configurationProvider;
            _logger = logger;
            _companiesProvider = companiesProvider;
            _activityLogService = activityLogService;
            _surveyPermissionManager = surveyPermissionManager;
            _supervisorSettingsManager = supervisorSettingsManager;
            _companyInstanceManager = companyInstanceManager;
            _ivrConfigurationService = ivrConfigurationService;
            _callHistoryCustomFieldsService = callHistoryCustomFieldsService;
        }

        [HttpGet]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<ActionResult<Infrastructure.Configuration>> Get([FromQuery] bool updateSurveyPermissions)
        {
            try
            {
                if (!await _companyInstanceManager.IsMultimodeInstanceInitialized())
                {
                    return BadRequest("CATI not initialized");
                }

                var allRoles = User.Claims
                    .Where(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                    .Select(c => c.Value).ToList();

                var evt = new StartSupervisorEvent();

                var configuration = await _configurationProvider.GetConfiguration(allRoles);
                if (updateSurveyPermissions)
                {
                    await _surveyPermissionManager.InitUserSurveyPermissions();
                }

                await _activityLogService.SaveAsync(evt);

                return configuration;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("company")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<ActionResult<string>> GetCurrentCompanyName()
        {
            var company = await _companiesProvider.GetCurrentCompany();

            return company.Name;
        }

        [HttpGet("companyid")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<ActionResult<int>> GetCurrentCompanyId()
        {
            var company = await _companiesProvider.GetCurrentCompany();

            if (company == null)
            {
                return BadRequest("Company does not exist");
            }

            return company.Id;
        }

        [HttpPost("oldsuper")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<bool> SetOldSupervisorAsDefault()
        {
            return await _supervisorSettingsManager.SetIsNewStyle(false);
        }

        [HttpPost("density")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        [SwaggerResponse(204, "No response, table density is successfully set.")]
        [SwaggerResponse(400, "Bad request.")]
        public async Task<ActionResult> SetTableDensity([FromBody] string density)
        {
            var isSuccessful = await _supervisorSettingsManager.SetTableDensity(density);

            if (!isSuccessful)
            {
                return BadRequest($"Cannot set table density = {density}");
            }

            return NoContent();
        }

        [HttpGet("customivrenabled")]
        [Authorize(Policy = AuthorizePolicies.TrustedSubsystemPolicy)]
        public async Task<ActionResult<bool>> IsCustomIvrEnabled(int companyId)
        {
            var customIvrEnabled = await _ivrConfigurationService.IsCustomIvrEnabled(companyId);

            return Ok(customIvrEnabled);
        }

        [HttpGet("callhistorycustomfields")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
        public async Task<ActionResult<List<CallHistoryCustomField>>> GetCallHistoryCustomFields()
        {
            var customFields = await _callHistoryCustomFieldsService.GetCallHistoryCustomFields();

            return Ok(customFields);
        }

        [HttpPut("callhistorycustomfields")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        public async Task<ActionResult> SetCallHistoryCustomFields(List<CallHistoryCustomField> customFields)
        {
            await _callHistoryCustomFieldsService.SetCallHistoryCustomFields(customFields);

            return NoContent();
        }
    }
}