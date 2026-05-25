using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class FrozenITimezoneQueries: ITimezoneQueries
    {
        public List<TimeZoneData> ActiveTimeZones{ get; set; } =  new List<TimeZoneData> {};

        public Task<IEnumerable<CustomTimezone>> GetActiveTimezones(int companyId)
        {
            throw new NotImplementedException();
        }

        public async Task<TimeZoneData> GetById(int companyId, int timeZoneId)
        {
            return await Task.FromResult(ActiveTimeZones.FirstOrDefault(t => t.Id == timeZoneId));
        }
    }
    public class FrozenTimezoneService : ITimezoneService
    {
        public int DefaultCallCenterTimezoneId { get; set; } = 0;

        public TimeSpan DifferenceFromUtc { get; set; } = TimeSpan.Zero;

        public TimeZoneInfo TimeZoneInfo { get; set; } = TimeZoneInfo.Local;

        public TimeZoneInfo TimeZoneInfoForCallCenterTimezone { get; set; } = TimeZoneInfo.Local;

        public Task<DateTime> ConvertTimeToUtc(int companyId, int timezoneId, DateTime localTime)
        {
            throw new NotImplementedException();
        }

        public Task<DateTime> ConvertTimeFromUtc(int companyId, int timezoneId, DateTime utcTime)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetTimezoneIdOrDefaultCallCenterTimezoneId(int companyId, int? timezoneId)
        {
            throw new NotImplementedException();
        }

        public async Task<TimeSpan> GetDifferenceFromUtc(int companyId, int timezoneId, DateTime utcTime)
        {
            return await Task.FromResult(DifferenceFromUtc);
        }

        public async Task<TimeZoneInfo> GetTimezoneInfo(int companyId, int sid)
        {
            return await Task.FromResult(sid == DefaultCallCenterTimezoneId ? TimeZoneInfoForCallCenterTimezone : TimeZoneInfo);
        }

        public async Task<int> GetDefaultCallCenterTimezoneId(int companyId)
        {
            return await Task.FromResult(DefaultCallCenterTimezoneId);
        }

        public async Task<TimeSpan> GetDifferenceFromUtc(int companyId, int timezoneId)
        {
            return await Task.FromResult(DifferenceFromUtc);
        }

        public TimeSpan GetDifferenceFromUtc(CustomTimezone timezone)
        {
            return DifferenceFromUtc;
        }

        public Task<List<CustomTimezone>> GetActiveTimezones(int companyId)
        {
            throw new NotImplementedException();
        }

        public Task<CustomTimezone> GetTimeZone(int companyId, int timezoneId)
        {
            throw new NotImplementedException();
        }
    }
}