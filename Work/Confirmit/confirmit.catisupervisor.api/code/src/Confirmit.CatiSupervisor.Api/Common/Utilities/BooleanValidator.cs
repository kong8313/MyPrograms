namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class BooleanValidator : ISettingValidator
    {
        public bool Validate(string settingValue)
        {
            return bool.TryParse(settingValue, out var _);
        }
    }
}
