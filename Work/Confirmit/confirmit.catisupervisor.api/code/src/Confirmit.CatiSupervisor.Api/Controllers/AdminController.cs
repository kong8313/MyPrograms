using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.Configuration;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.Security.Crypto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [AuthorizeAnyPolicy(AuthorizePolicies.AccessCatiSupervisorPolicy, AuthorizePolicies.TrustedSubsystemPolicy)]
    [Route("[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private static readonly List<string> isCatiAdministratorOrProsUser = new List<string>
        {
            SystemPermissions.SystemCatiAdministrate, SystemPermissions.SystemCatiSupervisorAdmin,
            SystemPermissions.AccountRead
        };
        
        private readonly Dictionary<string, List<string>> _permissionsForSettings = new Dictionary<string, List<string>>
        {
            {"Console.CompanyLogoUrl", new List<string> {SystemPermissions.SystemCatiAdministrate}},
            
            {"Console.Metrics.EnableLoginSessionDuration", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableBreakDuration", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableAverageConnectedCallTime", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableAverageWrapTime", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallConnectedTime", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallAttempts", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallsConnected", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableRefusals", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableAppointmentsMade", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableInterviewsCompleted", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableInterviewsCompletedPerHour", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallAttemptsPerHour", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallAttemptsPerComplete", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableTotalCompletedInterviews", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableAverageCompletedInterviewsPerHour", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableAverageCallAttemptsPerHour", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableInterviewerMetrics", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableTotalInterviewingTime", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableInterviewsCompletedPerHourBelowAverageComparison", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableInterviewsCompletedPerHourAboveAverageComparison", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallAttemptsPerHourBelowAverageComparison", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallAttemptsPerHourAboveAverageComparison", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallAttemptsPerCompleteBelowAverageComparison", isCatiAdministratorOrProsUser},
            {"Console.Metrics.EnableCallAttemptsPerCompleteAboveAverageComparison", isCatiAdministratorOrProsUser},
        };

        private readonly Dictionary<string, ISettingValidator> _validatorsForSettings = new Dictionary<string, ISettingValidator>
        {
            {"Console.CompanyLogoUrl", new CompanyLogoUrlValidator()},
            {"Alerting.SchedulingErrors.IsAlertEnabled", new BooleanValidator()},
            {"Alerting.SchedulingErrors.NumberOfErrors", new PositiveIntegerValidator()},
            {"Alerting.SchedulingErrors.TimePeriod", new TimeSpanValidator()},
            {"Alerting.SchedulingErrors.NotificationFrequency", new TimeSpanValidator()},

            {"Alerting.NoCalls.IsAlertEnabled", new BooleanValidator()},
            {"Alerting.NoCalls.NotificationFrequency", new TimeSpanValidator()},
            {"Alerting.NoCalls.NumberOfInterviewers", new PositiveIntegerValidator()},
            {"Alerting.NoCalls.NumberOfMinutes", new PositiveIntegerValidator()},
            {"Alerting.NoCalls.ExcludedInterviewerGroups", new DefaultValidator()},

            {"Alerting.SelectingState.IsAlertEnabled", new BooleanValidator()},
            {"Alerting.SelectingState.NotificationFrequency", new TimeSpanValidator()},
            {"Alerting.SelectingState.NumberOfInterviewers", new PositiveIntegerValidator()},
            {"Alerting.SelectingState.NumberOfMinutes", new PositiveIntegerValidator()},
            {"Alerting.SelectingState.ExcludedInterviewerGroups", new DefaultValidator()},

            {"Alerting.WaitingState.IsAlertEnabled", new BooleanValidator()},
            {"Alerting.WaitingState.NotificationFrequency", new TimeSpanValidator()},
            {"Alerting.WaitingState.NumberOfInterviewers", new PositiveIntegerValidator()},
            {"Alerting.WaitingState.NumberOfMinutes", new PositiveIntegerValidator()},
            {"Alerting.WaitingState.ExcludedInterviewerGroups", new DefaultValidator()},
            
            {"Console.Metrics.EnableLoginSessionDuration", new BooleanValidator()},
            {"Console.Metrics.EnableBreakDuration", new BooleanValidator()},
            {"Console.Metrics.EnableAverageConnectedCallTime", new BooleanValidator()},
            {"Console.Metrics.EnableAverageWrapTime", new BooleanValidator()},
            {"Console.Metrics.EnableCallConnectedTime", new BooleanValidator()},
            {"Console.Metrics.EnableCallAttempts", new BooleanValidator()},
            {"Console.Metrics.EnableCallsConnected", new BooleanValidator()},
            {"Console.Metrics.EnableRefusals", new BooleanValidator()},
            {"Console.Metrics.EnableAppointmentsMade", new BooleanValidator()},
            {"Console.Metrics.EnableInterviewsCompleted", new BooleanValidator()},
            {"Console.Metrics.EnableInterviewsCompletedPerHour", new BooleanValidator()},
            {"Console.Metrics.EnableCallAttemptsPerHour", new BooleanValidator()},
            {"Console.Metrics.EnableCallAttemptsPerComplete", new BooleanValidator()},
            {"Console.Metrics.EnableTotalCompletedInterviews", new BooleanValidator()},
            {"Console.Metrics.EnableAverageCompletedInterviewsPerHour", new BooleanValidator()},
            {"Console.Metrics.EnableAverageCallAttemptsPerHour", new BooleanValidator()},
            {"Console.Metrics.EnableInterviewerMetrics", new BooleanValidator()},
            {"Console.Metrics.EnableTotalInterviewingTime", new BooleanValidator()},
            {"Console.Metrics.EnableInterviewsCompletedPerHourBelowAverageComparison", new BooleanValidator()},
            {"Console.Metrics.EnableInterviewsCompletedPerHourAboveAverageComparison", new BooleanValidator()},
            {"Console.Metrics.EnableCallAttemptsPerHourBelowAverageComparison", new BooleanValidator()},
            {"Console.Metrics.EnableCallAttemptsPerHourAboveAverageComparison", new BooleanValidator()},
            {"Console.Metrics.EnableCallAttemptsPerCompleteBelowAverageComparison", new BooleanValidator()},
            {"Console.Metrics.EnableCallAttemptsPerCompleteAboveAverageComparison", new BooleanValidator()},
        };
        
        private readonly Dictionary<string, ISettingFormatter> _formattersForSettings = new Dictionary<string, ISettingFormatter>
        {
            {"Alerting.SchedulingErrors.TimePeriod", new TimeSpanFormatter()},
            {"Alerting.SchedulingErrors.NotificationFrequency", new TimeSpanFormatter()},
            {"Alerting.NoCalls.NotificationFrequency", new TimeSpanFormatter()},
            {"Alerting.WaitingState.NotificationFrequency", new TimeSpanFormatter()},
            {"Alerting.SelectingState.NotificationFrequency", new TimeSpanFormatter()},
        };

        private readonly IConfirmitAccountsClient _confirmitAccountsClient;
        private readonly ICompanyInstanceManager _companyInstanceManager;
        private readonly ICompaniesProvider _companiesProvider;
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly IConfirmitCompanySettingsProvider _companySettingsProvider;
        private readonly SettingsService _settingsService;

        public AdminController(
            ICompaniesProvider companiesProvider,
            IConfirmitAccountsClient confirmitAccountsClient,
            ICompanyInstanceManager companyInstanceManager,
            ISystemSettingsCache systemSettingsCache,
            IUserInfoProvider userInfoProvider,
            IConfirmitCompanySettingsProvider companySettingsProvider,
            SettingsService settingsService)
        {
            _companiesProvider = companiesProvider;
            _confirmitAccountsClient = confirmitAccountsClient;
            _companyInstanceManager = companyInstanceManager;
            _systemSettingsCache = systemSettingsCache;
            _userInfoProvider = userInfoProvider;
            _companySettingsProvider = companySettingsProvider;
            _settingsService = settingsService;
        }

        [HttpGet("companies")]
        public async Task<ActionResult<IEnumerable<CompanyListItem>>> GetCompanies(
            [FromQuery] string name = null,
            [FromQuery] string orderBy = null,
            [FromQuery] bool orderAsc = true,
            [FromQuery] int? companyId = null
            )
        {
            var companies = await _companiesProvider.GetCompaniesWithCatiAddon().ToListAsync();

            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(orderBy) && !companyId.HasValue)
            {
                return companies;
            }

            IEnumerable<CompanyListItem> companiesFilteredAndSorted = companies;
            if (!string.IsNullOrWhiteSpace(name))
            {
                companiesFilteredAndSorted = companiesFilteredAndSorted.Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }
            if (companyId.HasValue)
            {
                companiesFilteredAndSorted = companiesFilteredAndSorted.Where(x => x.CompanyId == companyId);
            }

            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                var property = typeof(CompanyListItem).GetProperty(orderBy, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                companiesFilteredAndSorted = orderAsc
                    ? companiesFilteredAndSorted.OrderBy(x => property.GetValue(x))
                    : companiesFilteredAndSorted.OrderByDescending(x => property.GetValue(x));
            }

            return companiesFilteredAndSorted.ToList();
        }

        [HttpPost]
        [Route("switch")]
        public async Task<ActionResult<object>> SwitchCompany([FromBody] CompanyListItem company)
        {
            var stringEncryption = new StringEncryption(ConfirmitConfiguration.GetStringValue("Aes128Key", string.Empty));

            var companyIsAvailable = await _companiesProvider.CheckIfCompanyIsAvailableForSwitch(company.CompanyId);

            if (companyIsAvailable)
            {
                return new { CompanyId = stringEncryption.EncryptString(company.CompanyId.ToString()) };
            }

            return StatusCode(500, "Company is not available.");
        }

        [HttpPut]
        [Route("companies")]
        [Authorize(Policy = AuthorizePolicies.SystemAdministratePolicy)]
        public async Task<ActionResult<object>> InitializeCompanyByName([FromBody] CompanyListItem company)
        {
            var companyId = (await _confirmitAccountsClient.GetCompanyByNameAsync(company.Name)).Id;

            await _companyInstanceManager.InitializeMultimodeInstance(companyId);

            return NoContent();
        }

        [HttpPut]
        [Route("companies/{id}")]
        [AuthorizeAnyPolicy(AuthorizePolicies.SystemAdministratePolicy, AuthorizePolicies.TrustedSubsystemPolicy)]
        public async Task<ActionResult<object>> InitializeCompanyById(int id)
        {
            await _companyInstanceManager.InitializeMultimodeInstance(id);

            return NoContent();
        }

        [HttpDelete]
        [Route("companies/{id}")]
        [AuthorizeAnyPolicy(AuthorizePolicies.SystemAdministratePolicy, AuthorizePolicies.TrustedSubsystemPolicy)]
        public async Task<ActionResult<object>> DeinitializeCompanyById(int id)
        {
            await _companyInstanceManager.DeinitializeMultimodeInstance(id);

            return NoContent();
        }

        [HttpDelete]
        [Route("companies/{id}/database")]
        [AuthorizeAnyPolicy(AuthorizePolicies.SystemAdministratePolicy, AuthorizePolicies.TrustedSubsystemPolicy)]
        public async Task<ActionResult<object>> RemoveCatiInstanceDatabase(int id)
        {
            await _companyInstanceManager.RemoveCatiInstanceDatabase(id);

            return NoContent();
        }

        [HttpPut]
        [Route("companies/{id}/settings")]
        [Authorize(Policy = AuthorizePolicies.SystemAdministratePolicy)]
        public async Task<ActionResult<object>> UpdateCompanySettings(int id, [FromBody] CatiCompanySettings settings)
        {
            await _companySettingsProvider.UpdateCatiCompanySettings(id, settings);

            return NoContent();
        }

        [HttpGet]
        [Route("companies/{id}/settings")]
        [Authorize(Policy = AuthorizePolicies.SystemAdministratePolicy)]
        public async Task<ActionResult<CatiCompanySettings>> GetCompanySettings(int id)
        {
            var settings = await _companySettingsProvider.GetCatiCompanySettings(id);

            return Ok(settings);
        }

        [HttpPut]
        [Route("settings/{name}")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<object> SetSetting([FromRoute] string name, [FromBody] string value)
        {
            if (!IsSettingAvailableForUser(name))
            {
                return Forbid();
            }

            if (!IsSettingValid(name, value))
            {
                return BadRequest();
            }

            var formattedValue = value;

            if (_formattersForSettings.ContainsKey(name))
            {
                formattedValue = _formattersForSettings[name].Format(value);
            }

            _systemSettingsCache.Set(name, formattedValue, _userInfoProvider.CompanyId);

            return NoContent();

        }

        [HttpGet]
        [Route("settings/{name}")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<string> GetSetting([FromRoute] string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest();
            }

            if (!IsSettingAvailableForUser(name))
            {
                return Forbid();
            }

            var systemSettingValue = _systemSettingsCache.GetWithNoCache(name, _userInfoProvider.CompanyId);

            return Ok(systemSettingValue);

        }

        [HttpGet("settings")]
        [Authorize(Policy = AuthorizePolicies.AccessSettingsPolicy)]
        public ActionResult<IEnumerable<Setting>> GetSettings([FromQuery] string settingNames)
        {
            if (string.IsNullOrEmpty(settingNames))
            {
                return NoContent();
            }

            var settings = _settingsService.GetSettings(
                settingNames.Split(",")
                .Select(x => x.Trim())
                .Where(_validatorsForSettings.ContainsKey)
                .ToArray(), _userInfoProvider.CompanyId);
            return Ok(settings);
        }

        [Authorize(Policy = AuthorizePolicies.AccessSettingsPolicy)]
        [HttpPut("settings")]
        public ActionResult SetSettings([FromBody] Setting[] settings)
        {
            if (settings.Length == 0)
            {
                return NoContent();
            }

            var validatedSettings = settings
                .Where(x => _validatorsForSettings.ContainsKey(x.Name) && IsSettingValid(x.Name, x.Value))
                .Select(FormatSettings)
                .ToArray();

            _settingsService.SetSettings(validatedSettings, _userInfoProvider.CompanyId);

            return Ok();
        }

        private Setting FormatSettings(Setting setting)
        {
            if (_formattersForSettings.ContainsKey(setting.Name))
            {
                setting.Value = _formattersForSettings[setting.Name].Format(setting.Value);
            }

            return setting;
        }

        private bool IsSettingAvailableForUser(string settingName)
        {
            return User.IsInRole(SystemPermissions.SystemAdministrate) ||
                   _permissionsForSettings.ContainsKey(settingName) &&
                   _permissionsForSettings[settingName].Any(permission => User.IsInRole(permission));
        }

        private bool IsSettingValid(string name, string value)
        {
            return !_validatorsForSettings.ContainsKey(name) || _validatorsForSettings[name].Validate(value);
        }
    }
}
