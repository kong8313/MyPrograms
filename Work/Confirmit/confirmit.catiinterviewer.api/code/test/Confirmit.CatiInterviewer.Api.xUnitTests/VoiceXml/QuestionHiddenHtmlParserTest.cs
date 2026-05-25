using Confirmit.CatiInterviewer.Api.VoiceXml;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.VoiceXml
{
    public class QuestionHiddenHtmlParserTest
    {
        [Fact]
        public void CorrectDivWithTrueValue_IsAudioAvailableIsTrue()
        {
            var questionText = "Lorem ipsum dolor sit amet, massa bibendum vestibulum, diam sem." +
                               "<DIV id=\"ivr_hidden\" style=\"DISPLAY: none\"> <audio>true</audio></DIV>";

            var target = new QuestionHiddenHtmlParser();

            var surveyExtraData = new SurveyExtraData();

            target.Parse(questionText, surveyExtraData);

            Assert.True(surveyExtraData.IsAudioAvailable, "IsAudioAvailable expected to be 'true'");
        }

        [Fact]
        public void CorrectDivWithFalseValue_IsAudioAvailableIsFalse()
        {
            var questionText = "Lorem ipsum dolor sit amet, massa bibendum vestibulum, diam sem." +
                               "<DIV id=\"ivr_hidden\" style=\"DISPLAY: none\"> <audio>false</audio></DIV>";

            var target = new QuestionHiddenHtmlParser();

            var surveyExtraData = new SurveyExtraData();

            target.Parse(questionText, surveyExtraData);

            Assert.False(surveyExtraData.IsAudioAvailable, "IsAudioAvailable expected to be 'false'");
        }

        [Fact]
        public void ThereIsNoDiv_IsAudioAvailableIsTrue()
        {
            var questionText = "Lorem ipsum dolor sit amet, massa bibendum vestibulum, diam sem.";

            var target = new QuestionHiddenHtmlParser();

            var surveyExtraData = new SurveyExtraData();

            target.Parse(questionText, surveyExtraData);

            Assert.True(surveyExtraData.IsAudioAvailable, "IsAudioAvailable expected to be 'true'");
        }

        [Fact]
        public void ThereAreTwoDivs_TheFirstValueIsEffective()
        {
            var questionText = "Lorem ipsum dolor sit amet, massa bibendum vestibulum, diam sem." +
                               "<DIV id=\"ivr_hidden\" style=\"DISPLAY: none\"> <audio>false</audio></DIV>" +
                               "<DIV id=\"ivr_hidden\" style=\"DISPLAY: none\"> <audio>true</audio></DIV>";

            var target = new QuestionHiddenHtmlParser();

            var surveyExtraData = new SurveyExtraData();

            target.Parse(questionText, surveyExtraData);

            Assert.False(surveyExtraData.IsAudioAvailable, "IsAudioAvailable expected to be 'false'");
        }

        [Fact]
        public void InvalidDiv_ExceptionIsSwallowedAndIsAudioAvailableIsTrue()
        {
            var questionText = "Lorem ipsum dolor sit amet, massa bibendum vestibulum, diam sem." +
                               "<DIV id=\"ivr_hidden\" style=\"DISPLAY: none\"> <<< <audio>false</audio></DIV>";

            var target = new QuestionHiddenHtmlParser();

            var surveyExtraData = new SurveyExtraData();

            target.Parse(questionText, surveyExtraData);

            Assert.True(surveyExtraData.IsAudioAvailable, "IsAudioAvailable expected to be 'true'");
        }
    }
}