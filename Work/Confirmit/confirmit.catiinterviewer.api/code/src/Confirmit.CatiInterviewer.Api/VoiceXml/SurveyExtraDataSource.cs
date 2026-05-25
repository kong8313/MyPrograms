using System.Linq;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel;
using Confirmit.CatiInterviewer.Api.VoiceXml.Utils;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    public class SurveyExtraDataSource : ISurveyExtraDataSource
    {
        private readonly IQuestionHiddenHtmlParser _questionHiddenHtmlParser;
        private readonly IAudioUrlFactory _audioUrlFactory;

        public SurveyExtraDataSource(IQuestionHiddenHtmlParser questionHiddenHtmlParser, IAudioUrlFactory audioUrlFactory)
        {
            _questionHiddenHtmlParser = questionHiddenHtmlParser;
            _audioUrlFactory = audioUrlFactory;
        }

        public SurveyExtraData Read(int companyId, string projectId, Question surveyQuestion, SettingsModel settingsModel, string langId)
        {
            LanguageSpecificSettingsModel languageSettings = settingsModel.LanguageSpecificSettings.FirstOrDefault(x => x.LanguageId.ToString() == langId);
            if (languageSettings == null)
            {
                languageSettings = new LanguageSpecificSettingsModel
                {
                    WrongInputAudioUrl = "",
                    WrongInputText = "Please, try again",
                    WrongInputExitAudioUrl = "",
                    WrongInputExitText = "Your input is not recognized. Goodbye."
                };
            }
            var surveyExtraData = new SurveyExtraData
            {
                WrongInputAudioUrl = languageSettings.WrongInputAudioUrl,
                WrongInputText = languageSettings.WrongInputText,
                WrongInputExitAudioUrl = languageSettings.WrongInputExitAudioUrl,
                WrongInputExitText = languageSettings.WrongInputExitText,
                TermChar = settingsModel.TermChar,
                RecordType = settingsModel.RecordType,
                Beep = settingsModel.Beep.ToString().ToLower(),
                MaxTime = settingsModel.MaxTime.ToString() + "s",
                FinalSilence = settingsModel.FinalSilence.ToString() + "s",
                DtmfTerm = settingsModel.DtmfTerm.ToString().ToLower()
            };

            _questionHiddenHtmlParser.Parse(surveyQuestion.Text, surveyExtraData);

            surveyExtraData.AudioUrl = surveyExtraData.IsAudioAvailable
                ? _audioUrlFactory.Create(companyId, projectId, surveyQuestion.QuestionId, langId) 
                : null;

            return surveyExtraData;
        }
    }
}