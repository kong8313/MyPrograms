using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class TimezoneDataService
    {
        private readonly ITimezoneQueries _timezoneQueries;
        private readonly ITimezoneService _timezoneService;

        public TimezoneDataService(
            ITimezoneQueries timezoneQueries,
            ITimezoneService timezoneService)
        {
            _timezoneQueries = timezoneQueries;
            _timezoneService = timezoneService;
        }

        public async Task<IEnumerable<TimeZoneData>> GetActiveTimezones(int companyId)
        {
            var timezones = await _timezoneQueries.GetActiveTimezones(companyId);
            var res = new List<TimeZoneData>();
            foreach (var timezone in timezones)
            {
                var bias = _timezoneService.GetDifferenceFromUtc(timezone);
                res.Add(new TimeZoneData()
                {
                    Id = timezone.Id,
                    Name = timezone.Name,
                    Bias = Convert.ToInt32(bias.TotalMinutes)
                });
            }

            return res;
        }
    }
}
