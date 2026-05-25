using System;

namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class TimeSpanValidator : ISettingValidator
    {
        public bool Validate(string settingValue)
        {
            var couldParse = int.TryParse(settingValue, out var result);
            return couldParse && result > 0;
        }
    }
}
