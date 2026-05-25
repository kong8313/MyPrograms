using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.NetCore.Cati.Framework.Services.Timezone
{
    public interface ITimezoneService
    {
        Task<DateTime> ConvertTimeToUtc(int companyId, int timezoneId, DateTime localTime);

        Task<DateTime> ConvertTimeFromUtc(int companyId, int timezoneId, DateTime utcTime);

        Task<int> GetTimezoneIdOrDefaultCallCenterTimezoneId(int companyId, int? timezoneId);

        Task<CustomTimezone> GetTimeZone(int companyId, int timezoneId);

        Task<TimeSpan> GetDifferenceFromUtc(int companyId, int timezoneId);

        Task<TimeSpan> GetDifferenceFromUtc(int companyId, int timezoneId, DateTime utcTime);

        Task<TimeZoneInfo> GetTimezoneInfo(int companyId, int sid);

        Task<int> GetDefaultCallCenterTimezoneId(int companyId);

        TimeSpan GetDifferenceFromUtc(CustomTimezone timezone);

        Task<List<CustomTimezone>> GetActiveTimezones(int companyId);
    }
}