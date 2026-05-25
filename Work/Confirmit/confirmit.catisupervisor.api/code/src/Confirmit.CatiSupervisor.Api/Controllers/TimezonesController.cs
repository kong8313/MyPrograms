using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessResourcesPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class TimezonesController : ControllerBase
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ITimezoneService _timezoneService;
        private readonly TimezoneManagementService _timezoneManagementService;
        private readonly ILogger<TimezonesController> _logger;

        public TimezonesController(IUserInfoProvider userInfoProvider, ITimezoneService timezoneService, TimezoneManagementService timezoneManagementService, ILogger<TimezonesController> logger)
        {
            _timezoneService = timezoneService;
            _userInfoProvider = userInfoProvider;
            _timezoneManagementService = timezoneManagementService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomTimezone>>> GetActiveTimezones()
        {
            var companyId = _userInfoProvider.CompanyId;

            var timezones = await _timezoneService.GetActiveTimezones(companyId);

            return Ok(timezones);
        }

        [HttpGet("{timezoneId}")]
        [HttpGet("/timezone/{timezoneId}")]
        public async Task<ActionResult<CustomTimezone>> GetTimezone(int timezoneId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var result = await _timezoneService.GetTimeZone(companyId, timezoneId);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost("{timezoneId}/active")]
        [HttpPost("/timezone/{timezoneId}/active")]
        public async Task<ActionResult> ActivateTimezone(int timezoneId)
        {
            var companyId = _userInfoProvider.CompanyId;
            try
            {
                await _timezoneManagementService.ActivateTimezone(companyId, timezoneId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return NotFound();
            }
            return Ok();
        }
    }
}
