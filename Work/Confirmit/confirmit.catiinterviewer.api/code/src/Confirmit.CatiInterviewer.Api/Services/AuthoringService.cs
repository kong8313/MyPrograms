using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using AuthoringService;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.Configuration.Bootstrap;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using InterviewHistoryEntry = Confirmit.CatiInterviewer.WorkflowEngine.Models.InterviewHistoryEntry;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class AuthoringService : IAuthoringService
    {
        private readonly WebServiceRetryCaller _retryCaller;
        private readonly FusionAuthoringSoapClient _service;

        private const string ClientKey = "Cati.Backend-ACCD8359-BC33-4BC4-9BA1-4631E07F9B08";

        public AuthoringService(WebServiceRetryCaller retryCaller, IOptions<UrlSettingsProvider> urlSettings)
        {
            _retryCaller = retryCaller;

            string url;
            if (!string.IsNullOrEmpty(urlSettings.Value.WebServiceAuthoring))
            {
                url = urlSettings.Value.WebServiceAuthoring;
            }
            else if (BootstrapConfig.IsContainerEnvironment)
            {
                url = "http://internal-soap-14-api/confirmit/internalwebservices/14.0/FusionAuthoring.asmx";
            }
            else
            {
                url = new SystemSettingRepository().GetDefaultSetting("WebServiceUrl.Authoring").Value;
            }

            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? GetBinding<BasicHttpsBinding>()
                : GetBinding<BasicHttpBinding>();

            var customBinding = new CustomBinding(binding);

            _service = new FusionAuthoringSoapClient(
                customBinding,
                new EndpointAddress(url));
        }

        private static HttpBindingBase GetBinding<T>() where T : HttpBindingBase, new()
        {
            HttpBindingBase binding = new T
            {
                MaxReceivedMessageSize = 16777216,
                ReaderQuotas = { MaxArrayLength = 2147483647, MaxStringContentLength = 5242880, MaxDepth = 128 }
            };

            return binding;
        }

        public async Task<int> GetMaximumCatiInterviewers(int companyId)
        {
            return await _retryCaller.CallAsync(async () =>
                await _service.GetMaximumCatiInterviewersAsync(ClientKey, companyId));
        }

        public async Task<IEnumerable<InterviewHistoryEntry>> GetInterviewHistoryWithValidBackTo(string projectId, string respondentIdentity, int languageId, string domain)
        {
            var result = await _retryCaller.CallAsync(async () =>
                await _service.GetInterviewHistoryWithValidBackToAsync(ClientKey, projectId, respondentIdentity,
                    languageId, domain));
            return result.Select(ConvertToInternalInterviewHistoryEntryModel);
        }

        public async Task<IEnumerable<LanguageInfo>> GetSurveyLanguages(int companyId, string projectId)
        {
            using (new ExecutionTimeLogger())
            {
                var result =
                    await _retryCaller.CallAsync(async () =>
                        await _service.GetSurveyLanguagesAsync(ClientKey, projectId));
                return result.Select(ConvertToLanguageInfoModel);
            }
        }

        private static LanguageInfo ConvertToLanguageInfoModel(Language language)
        {
            return new LanguageInfo
            {
                Id = language.ID,
                Name = language.Name,
                IsDefault = language.IsDefaultLanguage
            };
        }

        private static InterviewHistoryEntry ConvertToInternalInterviewHistoryEntryModel(global::AuthoringService.InterviewHistoryEntry entry)
        {
            return new InterviewHistoryEntry
            {
                QuestionId = entry.QuestionId,
                QuestionName = entry.QuestionName,
                UrlQuery = entry.UrlQuery
            };
        }
    }
}
