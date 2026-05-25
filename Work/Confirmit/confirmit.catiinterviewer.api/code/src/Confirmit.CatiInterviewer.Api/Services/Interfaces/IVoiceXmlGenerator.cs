using System.Collections.Specialized;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IVoiceXmlGenerator
    {
        VoiceXmlPageModel ToVoiceXmlPageModel(int companyId, string projectId, Page surveyPage, SettingsModel settingsModel, NameValueCollection requestVariables);
    }
}