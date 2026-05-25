using System.Text.RegularExpressions;

namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class CompanyLogoUrlValidator : ISettingValidator
    {
        public bool Validate(string settingValue)
        {
            if (settingValue == "")
            {
                return true;
            }

            if (settingValue == null)
            {
                return false;
            }

            var result = new Regex(@"^((http|https)://)+([\w+?\.\w+])+([a-zA-Z0-9\~\!\@\#\$\%\^\&\*\(\)_\-\=\+\\\/\?\.\:\;\'\,]*)?$", RegexOptions.IgnoreCase).Match(settingValue);
            return result.Success;
        }
    }
}