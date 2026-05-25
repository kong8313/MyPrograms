using System;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.Configuration;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class SurveyLinksService : ISurveyLinksService
    {
        private readonly DomainProvider _domainProvider;
        private readonly RefitRetryCaller _refitRetryCaller;
        private readonly ISurveyLinksClient _surveyLinksClient;
        private readonly IConfirmitConfigurationService _confirmitConfigurationService;

        public SurveyLinksService(DomainProvider domainProvider,
            RefitRetryCaller refitRetryCaller,
            ISurveyLinksClient surveyLinksClient, 
            IConfirmitConfigurationService confirmitConfigurationService)
        {
            _domainProvider = domainProvider;
            _refitRetryCaller = refitRetryCaller;
            _surveyLinksClient = surveyLinksClient;
            _confirmitConfigurationService = confirmitConfigurationService;
        }

        public async Task<string> GetInterviewUrl(string projectId, int? languageId, int? respondentId, string respondentSid, int? catiInterviewerId, int companyId, bool isEnforceCatiHostnameEnabled)
        {
            var result = (
                await _refitRetryCaller.CallAsync(async () =>
                        await _surveyLinksClient.GetLinkByTypeAsync(projectId, SurveyLinkType.CatiUrl,
                            new SurveyLinkParameters {
                                LanguageId = languageId,
                                RespondentId = respondentId,
                                RespondentSid = respondentSid,
                                CatiInterviewerId = catiInterviewerId,
                                DomainOverride = isEnforceCatiHostnameEnabled ? null : _domainProvider.GetCommonDomain()
                            }),
                    "Confirmit.SurveyLinks.Api",
                    nameof(_surveyLinksClient.GetLinkByTypeAsync))
            ).Content;
 

            if (isEnforceCatiHostnameEnabled)
            {
                var multimodeBaseUrl = _confirmitConfigurationService.GetMultimodeBaseURL();
                var hostName = new Uri(multimodeBaseUrl).GetComponents(UriComponents.Host, UriFormat.Unescaped);
                return new UriBuilder(result.Url)
                {
                    Host = hostName
                }.Uri.ToString();
            }

            return result.Url;
        }
    }
}