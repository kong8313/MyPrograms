using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Configuration;
using Confirmit.Configuration.Bootstrap;
using System;

namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public static class UrlHelper
    {
        /// <summary>
        /// Retrieves the link for the browser-based console.
        /// </summary>
        /// <returns>The link for the browser-based console.</returns>
        public static string GetBrowserBasedConsoleLink()
        {
            var multimodeBaseUrl = ConfirmitConfiguration.GetStringValue("MultimodeBaseURL", string.Empty);
            var baseUrl = new Uri(multimodeBaseUrl).GetLeftPart(UriPartial.Authority);
            return $"{baseUrl}/catiinterviewer";
        }

        /// <summary>
        /// Retrieves the launch URL for the reviewer.
        /// </summary>
        /// <param name="systemSettingsProvider">The system settings provider.</param>
        /// <returns>The launch URL for the reviewer.</returns>
        public static string GetReviewerLaunchUrl(SystemSettingsProvider systemSettingsProvider)
        {
            var urlTemplate = GetReviewerUrlTemplate(systemSettingsProvider);

            return string.Format(urlTemplate, string.Empty);
        }

        /// <summary>
        /// Retrieves the URL template for the reviewer.
        /// </summary>
        /// <param name="systemSettingsProvider">The system settings provider.</param>
        /// <returns>The URL template for the reviewer.</returns>
        private static string GetReviewerUrlTemplate(SystemSettingsProvider systemSettingsProvider)
        {
            var urlTemplate = BootstrapConfig.IsContainerEnvironment
                ? $"https://{new UriBuilder(ConfirmitConfiguration.ConfirmitUrl).Host}/reviewer/{{0}}"
                : systemSettingsProvider.ReviewerSessionUrlTemplate;
            return urlTemplate;
        }
    }
}
