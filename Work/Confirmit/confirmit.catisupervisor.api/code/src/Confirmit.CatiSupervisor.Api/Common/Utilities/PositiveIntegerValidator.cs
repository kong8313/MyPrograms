namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class PositiveIntegerValidator : ISettingValidator
    {
        public bool Validate(string settingValue)
        {
            if (int.TryParse(settingValue, out var positiveInt))
            {
                return positiveInt > 0;
            };

            return false;
        }
    }
}
