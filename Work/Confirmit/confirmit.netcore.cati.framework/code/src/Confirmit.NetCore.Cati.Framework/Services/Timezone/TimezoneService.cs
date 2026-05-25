using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;
using Microsoft.Extensions.Caching.Memory;

namespace Confirmit.NetCore.Cati.Framework.Services.Timezone
{
    public class TimezoneService : ITimezoneService
    {
        private readonly IMemoryCache _cache;
        private readonly ITimezoneRepository _timezoneRepository;
        private readonly ICallCenterRepository _callCenterRepository;

        public TimezoneService(IMemoryCache cache, ITimezoneRepository timezoneRepository, ICallCenterRepository callCenterRepository)
        {
            _cache = cache;
            _timezoneRepository = timezoneRepository;
            _callCenterRepository = callCenterRepository;
        }

        private static readonly DateTime BaseDateOfAdjustmentRuleTime =
            new DateTime(0001, 01, 01, 00, 00, 00, DateTimeKind.Unspecified); //0001-01-01T00:00:00Z

        /// <summary>
        /// Get active timezones for specific company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns>List of <see cref="CustomTimezone"/> objects</returns>
        public async Task<List<CustomTimezone>> GetActiveTimezones(int companyId)
        {
            var result = await _timezoneRepository.GetActiveTimezones(companyId);
            return result;
        }

        /// <summary>
        /// Gets the timezone info from database and creates new <see cref="TimeZoneInfo"/> object according this data.
        /// </summary>
        public async Task<TimeZoneInfo> GetTimezoneInfo(int companyId, int timezoneId)
        {
            return await _cache.GetOrCreateAsync($"GetTimezoneInfo.{companyId}_{timezoneId}", async entry =>
            {
                var entity = await _timezoneRepository.Get(companyId, timezoneId);
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return GetTimezoneInfo(entity);
            });
        }

        /// <summary>
        /// Converts local time in given time zone to UTC time.
        /// This function trims date milliseconds because we do not
        /// need milliseconds in Backend.
        /// </summary>
        /// <param name="companyId">Company identifier.</param>
        /// <param name="timezoneId">Time zone identifier.</param>
        /// <param name="localTime">Local time.</param>
        /// <returns>UTC time.</returns>
        public async Task<DateTime> ConvertTimeToUtc(int companyId, int timezoneId, DateTime localTime)
        {
            var info = await GetTimezoneInfo(companyId, timezoneId);
            localTime = new DateTime(
                localTime.Year,
                localTime.Month,
                localTime.Day,
                localTime.Hour,
                localTime.Minute,
                localTime.Second,
                DateTimeKind.Unspecified);

            if (info.IsInvalidTime(localTime))
            {
                throw new NotSupportedException(
                    "In respondent time zone entered time is invalid. It is connected with daylight savings.");
            }

            return TimeZoneInfo.ConvertTimeToUtc(localTime, info);
        }

        /// <summary>
        /// Converts given UTC time to local time in given time zone.
        /// This function trims date milliseconds because we do not
        /// need milliseconds in Backend.
        /// </summary>
        /// <param name="companyId">Company identifier.</param>
        /// <param name="timezoneId">Time zone identifier.</param>
        /// <param name="utcTime">UTC time.</param>
        /// <returns>Time in given time zone.</returns>
        public async Task<DateTime> ConvertTimeFromUtc(int companyId, int timezoneId, DateTime utcTime)
        {
            var info = await GetTimezoneInfo(companyId, timezoneId);

            return ConvertTimeFromUtc(info, utcTime);
        }

        public async Task<int> GetDefaultCallCenterTimezoneId(int companyId)
        {
            return await _cache.GetOrCreateAsync($"GetDefaultCallCenterTimezoneId.{companyId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                var callCenter = await _callCenterRepository.GetDefaultCallCenter(companyId);
                return callCenter.LocalTimezoneId;
            });
        }

        public async Task<int> GetTimezoneIdOrDefaultCallCenterTimezoneId(int companyId, int? timezoneId)
        {
            return timezoneId.GetValueOrDefault() == 0 ? await GetDefaultCallCenterTimezoneId(companyId) : timezoneId.Value;
        }

        public async Task<CustomTimezone> GetTimeZone(int companyId, int timezoneId)
        {
            return await _cache.GetOrCreateAsync($"GetTimeZone.{companyId}_{timezoneId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                timezoneId = await GetTimezoneIdOrDefaultCallCenterTimezoneId(companyId, timezoneId);

                return await _timezoneRepository.Get(companyId, timezoneId);
            });
        }

        public async Task<TimeSpan> GetDifferenceFromUtc(int companyId, int timezoneId)
        {
            var utcNow = DateTime.UtcNow;
            return await GetDifferenceFromUtc(companyId, timezoneId, utcNow);
        }

        public async Task<TimeSpan> GetDifferenceFromUtc(int companyId, int timezoneId, DateTime utcTime)
        {
            var respTime = await ConvertTimeFromUtc(companyId, timezoneId, utcTime);
            return utcTime - respTime;
        }


        public TimeSpan GetDifferenceFromUtc(CustomTimezone timezone)
        {
            var utcNow = DateTime.UtcNow;
            var info = GetTimezoneInfo(timezone);
            var respTime = ConvertTimeFromUtc(info, utcNow);
            return utcNow - respTime;
        }

        private DateTime ConvertTimeFromUtc(TimeZoneInfo info, DateTime utcTime)
        {
            utcTime = new DateTime(
                utcTime.Year,
                utcTime.Month,
                utcTime.Day,
                utcTime.Hour,
                utcTime.Minute,
                utcTime.Second,
                utcTime.Kind);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime, info);
        }
        
        private TimeZoneInfo GetTimezoneInfo(CustomTimezone entity)
        {
            if (entity == null)
            {
                throw new ArgumentException($"Time zone entity' us null.", nameof(entity));
            }

            if (entity.DaylightType != DaylightType.Disable && (entity.DaylightStart == null || entity.StandardStart == null))
            {
                throw new InvalidOperationException(
                    $"Time zone '{entity.Id}' has '{entity.DaylightType}' DST transition type, but DST transition time is not defined.");
            }

            var adjustmentRule = new List<TimeZoneInfo.AdjustmentRule>();

            switch (entity.DaylightType)
            {
                case DaylightType.Disable:
                    // time zones with DaylightType.Disable do not change winter/summer time
                    break;
                case DaylightType.Absolute:
                    adjustmentRule.Add(
                        TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
                            DateTime.MinValue.Date,
                            DateTime.MaxValue.Date,
                            TimeSpan.FromMinutes(-entity.DaylightBias),
                            TimeZoneInfo.TransitionTime.CreateFixedDateRule(
                                BaseDateOfAdjustmentRuleTime + entity.DaylightStart.Value.TimeOfDay,
                                entity.DaylightStart.Value.Month,
                                entity.DaylightStart.Value.Day),
                            TimeZoneInfo.TransitionTime.CreateFixedDateRule(
                                BaseDateOfAdjustmentRuleTime + entity.StandardStart.Value.TimeOfDay,
                                entity.StandardStart.Value.Month,
                                entity.StandardStart.Value.Day)
                        ));
                    break;
                case DaylightType.Relative:
                    adjustmentRule.Add(
                        TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
                            DateTime.MinValue.Date,
                            DateTime.MaxValue.Date,
                            TimeSpan.FromMinutes(-entity.DaylightBias),
                            TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
                                BaseDateOfAdjustmentRuleTime + entity.DaylightStart.Value.TimeOfDay,
                                entity.DaylightStart.Value.Month,
                                entity.DaylightStart.Value.Day, //number of week
                                (DayOfWeek)entity.DaylightDayOfWeek),
                            TimeZoneInfo.TransitionTime.CreateFloatingDateRule(
                                BaseDateOfAdjustmentRuleTime + entity.StandardStart.Value.TimeOfDay,
                                entity.StandardStart.Value.Month,
                                entity.StandardStart.Value.Day, //number of week
                                (DayOfWeek)entity.StandardDayOfWeek)
                        ));
                    break;
                default:
                    throw new NotSupportedException(
                        String.Format("DaylightType for CustomTimezone with ID = {0} is invalid", entity.Id));
            }

            return TimeZoneInfo.CreateCustomTimeZone(
                entity.StandardName,
                TimeSpan.FromMinutes(-entity.Bias),
                entity.Name,
                entity.StandardName,
                entity.DaylightName,
                adjustmentRule.ToArray());
        }
    }
}