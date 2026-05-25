namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    public interface IQuestionHiddenHtmlParser
    {
        void Parse(string questionText, SurveyExtraData surveyExtraData);
    }
}