using System;
using System.Collections.Specialized;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.Extensibility.Sdk;
using Confirmit.Extensibility.Sdk.SurveyEngine;
using Confirmit.CatiInterviewer.Api.VoiceXml.Utils;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    public class SurveyHandler : ISurveyHandler
    {
        private const string WixPath = "/wix/";
        private const int RedirectLimit = 3;
        private IConfirmitConfigurationService _confirmitConfigurationService;

        public SurveyHandler(IConfirmitConfigurationService confirmitConfigurationService)
        {
            _confirmitConfigurationService = confirmitConfigurationService;
        }

        public SurveyPageResponse PostSurveyPage(string projectId, NameValueCollection form)
        {
            var uri = GetSurveyFrontEndUrl(projectId, new NameValueCollection());

            var response = Loader.PostSurveyPage(uri, form);

            return HandleRedirect(uri, response);
        }

        private static SurveyPageResponse HandleRedirect(Uri initialUri, SurveyPageResponse response)
        {
            int attempt = 0;

            // We can receive redirect if Redirect function is used in survey.
            while (response.Status == SurveyPageStatus.Redirect && attempt++ <= RedirectLimit)
            {
                // Currently (V24) Survey Engine does not include __contenttype=xml in the query string 
                // when generating respondent url, so next line is doing it.
                Uri uri = response.RedirectUrl.MergeUriQuery(initialUri);

                response = Loader.GetSurveyPage(uri);
            }

            return response;
        }

        private string SurveyBaseUrl()
        {
            var surveyBaseUrl = _confirmitConfigurationService.DeployUrl() + WixPath;

            return surveyBaseUrl;
        }

        private Uri GetSurveyFrontEndUrl(string projectId, NameValueCollection query)
        {
            //TODO: USE PROPER useHTTPS param
            var uri = Loader.GetSurveyFrontEndUrl(
                "cati_" + projectId,
                SurveyBaseUrl(),
                query,
                _confirmitConfigurationService.EnforceSslOnSite());

            return uri;
        }
    }
}