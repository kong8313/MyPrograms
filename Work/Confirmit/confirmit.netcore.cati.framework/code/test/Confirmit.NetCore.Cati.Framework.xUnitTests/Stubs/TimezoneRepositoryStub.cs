using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.NetCore.Cati.Framework.xUnitTests.Stubs
{
    public class TimezoneRepositoryStub : ITimezoneRepository
    {
        public readonly Dictionary<int, CustomTimezone> Timezones = new Dictionary<int, CustomTimezone>();

        public void Add(CustomTimezone timezone)
        {
            Timezones[timezone.Id] = timezone;
        }

        public void AddSystemTimezones()
        {
            var zones = TimeZoneInfo.GetSystemTimeZones();
            for (var i = 0; i < zones.Count; i++)
            {
                var timeZoneInfo = zones[i];
                var customTimezone = ConvertToCustomTimezone(i + 1, timeZoneInfo);
                Add(customTimezone);
            }
        }
        
        public Task<CustomTimezone> Get(int companyId, int timezoneId)
        {
            return Task.FromResult(Timezones.ContainsKey(timezoneId) ? Timezones[timezoneId] : null);
        }
        
        public CustomTimezone ConvertToCustomTimezone(int id, TimeZoneInfo info)
        {
            CustomTimezone result;

            var rule = info.GetAdjustmentRules().SingleOrDefault(x => x.DateStart < DateTime.Now && x.DateEnd > DateTime.Now);

            if (rule == null)
            {
                result = new CustomTimezone(id, info.DisplayName, -Convert.ToInt32(info.BaseUtcOffset.TotalMinutes),
                    DaylightType.Disable, info.StandardName, null, 0, 0, info.DaylightName, null, 0, -60);
            }
            else
            {
                if (rule.DaylightTransitionStart.IsFixedDateRule != rule.DaylightTransitionEnd.IsFixedDateRule)
                    throw new Exception("unexpected timezone!");

                var standard = rule.DaylightTransitionEnd;
                var daylight = rule.DaylightTransitionStart;

                result = new CustomTimezone(
                    id,
                    info.DisplayName,
                    -Convert.ToInt32(info.BaseUtcOffset.TotalMinutes),
                    standard.IsFixedDateRule ? DaylightType.Absolute : DaylightType.Relative, info.StandardName,
                    new DateTime(2000, standard.Month, standard.Day, standard.TimeOfDay.Hour,
                        standard.TimeOfDay.Minute, 0), (int) standard.DayOfWeek, 0,
                    info.DaylightName,
                    new DateTime(2000, daylight.Month, daylight.Day, daylight.TimeOfDay.Hour,
                        daylight.TimeOfDay.Minute, 0), (int) daylight.DayOfWeek,
                    -Convert.ToInt32(rule.DaylightDelta.TotalMinutes));
            }

            return result;
        }

        public Task<List<CustomTimezone>> GetActiveTimezones(int companyId)
        {
            return Task.FromResult(Timezones.Values.ToList());
        }
    }
}