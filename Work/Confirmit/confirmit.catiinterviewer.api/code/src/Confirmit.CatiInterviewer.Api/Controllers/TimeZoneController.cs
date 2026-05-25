using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Controllers
{
    [Route("timezones")]
    [Authorize(Policy = "CatiInterviewerPolicy")]
    [ApiController]
    public class TimeZonesController : ControllerBase
    {

        private readonly AuthService _authService;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly TimezoneDataService _timezoneDataService;
        private readonly ITimezoneService _timezoneService;

        public TimeZonesController(
            AuthService authService,
            DispatcherFactory dispatcherFactory,
            TimezoneDataService timezoneDataService,
            ITimezoneService timezoneService)
        {
            _authService = authService;
            _dispatcherFactory = dispatcherFactory;
            _timezoneDataService = timezoneDataService;
            _timezoneService = timezoneService;
        }

        [Route("")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, timezone list.")]
        [LoggingScope]
        public async Task<ActionResult<IEnumerable<TimeZoneData>>> GetActiveTimezones()
        {
            var state = await GetConsoleState();
            var timezones = await _timezoneDataService.GetActiveTimezones(state.Person.CompanyId);
            return Ok(timezones);
        }

        [Route("time")]
        [HttpGet]
        [SwaggerResponse(200, "Ok, get time in utc or in respondents timezone.")]
        [LoggingScope]
        public async Task<ActionResult<String>> GetTimeInTimezone(int timezoneId, string dateTime, bool utc = false)
        {
            var state = await GetConsoleState();
            var date = DateTimeOffset.Parse(dateTime).UtcDateTime;
            try
            {
                var dateInTimezone = utc
                    ? await _timezoneService.ConvertTimeToUtc(state.Person.CompanyId, timezoneId, date)
                    : await _timezoneService.ConvertTimeFromUtc(state.Person.CompanyId, timezoneId, date);

                return Ok(dateInTimezone.ToString("o"));
            }
            catch (NotSupportedException)
            {
                // Handling invalid date and time 
                return BadRequest("Invalid date and time");
            }
        }

        private async Task<ConsoleState> GetConsoleState()
        {
            return (ConsoleState)HttpContext.Items["State"] ?? await GetDispatcher().GetAsync();
        }

        private IDispatcher GetDispatcher()
        {
            var (companyId, personId) = _authService.GetAuthInfoFromHttpContext(HttpContext);

            return _dispatcherFactory.Create(companyId, personId);
        }
    }
}
