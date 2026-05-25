using System;

namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class TimeSpanFormatter : ISettingFormatter
    {
        // Setting value comes as number of minutes
        public string Format(string settingValue)
        {
            return TimeSpan.FromMinutes(int.Parse(settingValue)).ToString();
        }
    }
}
