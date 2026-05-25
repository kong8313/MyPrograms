using System;

namespace Confirmit.NetCore.Cati.Framework.Services.Timezone
{
    public class CustomTimezone
    {
        public CustomTimezone(int id, string name, int bias, DaylightType daylightType, string standardName,
            DateTime? standardStart, int standardDayOfWeek, int standardBias, string daylightName,
            DateTime? daylightStart, int daylightDayOfWeek, int daylightBias)
        {
            Id = id;
            Name = name;
            Bias = bias;
            DaylightType = daylightType;
            StandardName = standardName;
            StandardStart = standardStart;
            StandardDayOfWeek = standardDayOfWeek;
            StandardBias = standardBias;
            DaylightName = daylightName;
            DaylightStart = daylightStart;
            DaylightDayOfWeek = daylightDayOfWeek;
            DaylightBias = daylightBias;
        }

        /// <summary>
        /// CustomTimezone identifier.
        /// </summary>
        public int Id { get; }
        
        /// <summary>
        /// CustomTimezone name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// The current bias for local time translation on this computer, in minutes. 
        /// The bias is the difference, in minutes, between Coordinated Universal Time (UTC) and local time.
        /// </summary>
        public int Bias { get; }
        
        /// <summary>
        /// CustomTimezone daylight type.
        /// </summary>
        public DaylightType DaylightType { get; }

        /// <summary>
        /// CustomTimezone name for standard time period.
        /// </summary>
        public string StandardName { get; }

        /// <summary>
        /// A date and local time when the transition from daylight saving time to standard time occurs.
        /// </summary>
        public DateTime? StandardStart { get; }

        /// <summary>
        /// The day of week when the transition from daylight saving time to standard time occurs.
        /// </summary>
        public int StandardDayOfWeek { get; }

        /// <summary>
        /// The bias value to be used during local time translations that occur during standard time. 
        /// In most time zones, the value of this member is zero.
        /// </summary>
        public int StandardBias { get; }

        /// <summary>
        /// CustomTimezone name for daylight time period.
        /// </summary>
        public string DaylightName { get; }

        /// <summary>
        /// A date and local time when the transition from standard time to daylight saving time occurs.
        /// </summary>
        public DateTime? DaylightStart { get; }

        /// <summary>
        /// The day of week when the transition from standard time to daylight saving time occurs.
        /// </summary>
        public int DaylightDayOfWeek { get; }

        /// <summary>
        /// The bias value to be used during local time translations that occur during daylight saving time.
        /// </summary>
        public int DaylightBias { get; }
    }

    public enum DaylightType
    {
        Disable = 1,
        Relative = 2,
        Absolute = 3,
    }
}