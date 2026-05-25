using System.Collections.Specialized;
using Confirmit.Extensibility.Sdk.SurveyEngine;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    public interface ISurveyHandler
    {
        SurveyPageResponse PostSurveyPage(string projectId, NameValueCollection form);
    }
}