namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class DefaultValidator : ISettingValidator
    {
        public bool Validate(string settingValue)
        {
            return true;
        }
    }
}
