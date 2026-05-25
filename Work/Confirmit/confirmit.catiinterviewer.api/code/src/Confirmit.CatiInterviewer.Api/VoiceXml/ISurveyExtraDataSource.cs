using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    public interface ISurveyExtraDataSource
    {
        SurveyExtraData Read(int companyId, string projectId, Question surveyQuestion, SettingsModel settingsModel, string langId);
    }
}