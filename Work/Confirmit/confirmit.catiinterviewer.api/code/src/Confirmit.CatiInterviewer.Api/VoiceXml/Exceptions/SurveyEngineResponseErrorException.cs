using System;
using Confirmit.Extensibility.Sdk.SurveyEngine;

namespace Confirmit.CatiInterviewer.Api.VoiceXml.Exceptions
{
    public class SurveyEngineResponseErrorException : Exception
    {
        public SurveyEngineResponseErrorException(SurveyPageResponse surveyPageResponse)
            : base(
            string.Format("Survey Engine has returned [{0}] status. HttpStatusCode: [{1}]. RedirectUrl: [{2}]",
                surveyPageResponse.Status, surveyPageResponse.HttpStatusCode, surveyPageResponse.RedirectUrl),
            surveyPageResponse.Exception)
        {
        }
    }
}