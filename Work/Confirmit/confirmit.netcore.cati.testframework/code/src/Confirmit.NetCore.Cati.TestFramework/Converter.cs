using Microsoft.Extensions.Configuration;
using System;

namespace Confirmit.NetCore.Cati.TestFramework
{
    public static class Converter
    {
        private const string SurveyProjectPattern = "p{0:D4}";

        public static long ProjectId2CampaingId(string projectId)
        {
            return long.Parse(projectId.Substring(1));
        }

        public static string AdjustCompanyName(IConfiguration configuration, string companyName)
        {
            var dynamicCompanyName = configuration.GetValue("IntegrationTests:DynamicCompanyName", true);

            if (!dynamicCompanyName)
            {
                return companyName;
            }

            // When running tests in container environment - we include interviewer api hostname in company name.
            // It allows backend to route notifications to the api being tested instead of the release version.   
            var hostname = Environment.GetEnvironmentVariable("Confirmit__Deployment__Hostname");
            if (!string.IsNullOrWhiteSpace(hostname))
            {
                companyName += $"[{hostname}]";
            }
            return companyName;
        }
    }
}