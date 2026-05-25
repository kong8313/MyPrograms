using System;
using System.Linq;
using System.Text.RegularExpressions;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Confirmit.CatiInterviewer.Api.Common
{
    public class DomainProvider
    {
        private readonly IConfirmitConfigurationService _confirmitConfigurationService;
        private readonly UrlSettingsProvider _urlSettingsProvider;

        private static readonly Regex DomainTest = new Regex("^([a-zA-Z0-9]([a-zA-Z0-9\\-]{0,61}[a-zA-Z0-9])?\\.)+[a-zA-Z]{2,6}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Singleline);

        public DomainProvider(IConfirmitConfigurationService confirmitConfigurationService, IOptions<UrlSettingsProvider> urlSettings)
        {
            _confirmitConfigurationService = confirmitConfigurationService;
            _urlSettingsProvider = urlSettings.Value;
        }

        public string GetCommonDomain()
        {
            var webCatiConsoleDomain = _confirmitConfigurationService.GetWebCatiConsoleDomain();
            if (!string.IsNullOrEmpty(webCatiConsoleDomain)) return webCatiConsoleDomain;

            var authoring = _confirmitConfigurationService.GetConfirmitUrl();

            var uri = new Uri(authoring);
            var domain = uri.Host;

            if (string.IsNullOrEmpty(_urlSettingsProvider.ProxySuffix))
            {
                if (domain.Count((x) => x == '.') == 1)
                {
                    return domain;
                }
                domain = domain.Substring(domain.IndexOf(".", StringComparison.OrdinalIgnoreCase) + 1);
                return DomainTest.IsMatch(domain) ? domain : null;
            }
            return _urlSettingsProvider.ProxySuffix;
        }
    }
}