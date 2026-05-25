using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Confirmit.CatiInterviewer.Api.VoiceXml;
using Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.VoiceXml
{
    public class VoiceXmlGeneratorTest
    {
        private SettingsModel _testSettingsModel;

        public VoiceXmlGeneratorTest()
        {
            _testSettingsModel = new SettingsModel
            {
                LanguageSpecificSettings = new LanguageSpecificSettingsModel[1],
                TermChar = "#",
                RecordType = "audio/x-wav",
                Beep = true,
                MaxTime = 20,
                FinalSilence = 10,
                DtmfTerm = true
            };

            _testSettingsModel.LanguageSpecificSettings[0] = new LanguageSpecificSettingsModel()
            {
                LanguageId = 9,
                WrongInputAudioUrl = "http://todotodotodo.wrong.input.com",
                WrongInputText = "Please, try again",
                WrongInputExitAudioUrl = "http://todotodotodo.wrong.input.exit.com",
                WrongInputExitText = "Your input is not recognized. Goodbye."
            };
        }
            
        [Fact]
        public void SystemFieldNamesWithEmptyRequestVariablesEmptyToString()
        {
            var target = new VoiceXmlGenerator(null);

            var systemFields = new List<SystemField>
            {
                new SystemField { Key = "key1", Value = "value1" },
                new SystemField { Key = "key2", Value = "value1" },
                new SystemField { Key = "key3", Value = "value1" },
            };

            var requestVariables = new NameValueCollection();

            const string expected = "key1 key2 key3";
            var actual = target.SystemFieldNames(systemFields, requestVariables);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void SystemFieldNamesWithoutCatiinterviewidFieldInRequestVariablesToString()
        {
            var target = new VoiceXmlGenerator(null);

            var systemFields = new List<SystemField>
            {
                new SystemField { Key = "key1", Value = "value1" },
                new SystemField { Key = "key2", Value = "value1" },
                new SystemField { Key = "key3", Value = "value1" },
            };

            var requestVariables = new NameValueCollection(){{ "key4", "value4" } };

            const string expected = "key1 key2 key3";
            var actual = target.SystemFieldNames(systemFields, requestVariables);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void SystemFieldNamesWithCatiinterviewidFieldInRequestVariablesToString()
        {
            var target = new VoiceXmlGenerator(null);

            var systemFields = new List<SystemField>
            {
                new SystemField { Key = "key1", Value = "value1" },
                new SystemField { Key = "key2", Value = "value1" },
                new SystemField { Key = "key3", Value = "value1" },
            };

            var requestVariables = new NameValueCollection()
            {
                { "catiinterviewid__", "catiinterviewid__id" },
                { "key4", "value4" }
            };

            const string expected = "key1 key2 key3 catiinterviewid__";
            var actual = target.SystemFieldNames(systemFields, requestVariables);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void SurveyPageIsNull_ExceptionIsThrown()
        {
            var target = new VoiceXmlGenerator(null);

            try
            {
                target.ToVoiceXmlPageModel(0, "", null, _testSettingsModel, new NameValueCollection());

                Assert.Fail("ArgumentException is expected but is not thrown");
            }
            catch (ArgumentException ex)
            {
                // The ArgumentException is expected
                const string expectedExceptionMessage = "surveyPage is [null].";

                Assert.Equal(expectedExceptionMessage, ex.Message);
            }
        }

        [Fact]
        public void SurveyPageQuestionIsNull_ExceptionIsThrown()
        {
            var target = new VoiceXmlGenerator(null);

            try
            {
                target.ToVoiceXmlPageModel(0, "", new Page { Questions = null }, _testSettingsModel, new NameValueCollection());

                Assert.Fail("ArgumentException is expected but is not thrown");
            }
            catch (ArgumentException ex)
            {
                // The ArgumentException is expected
                const string expectedExceptionMessage = "surveyPage.Questions is [null].";

                Assert.Equal(expectedExceptionMessage, ex.Message);
            }
        }
        
        [Fact]
        public void SurveyPageQuestionsCountIsZero_ExceptionIsThrown()
        {
            var target = new VoiceXmlGenerator(null);

            try
            {
                target.ToVoiceXmlPageModel(0, "", new Page { Questions = new List<Question>() }, _testSettingsModel, new NameValueCollection());

                Assert.Fail("ArgumentException is expected but is not thrown");
            }
            catch (ArgumentException ex)
            {
                // The ArgumentException is expected
                const string expectedExceptionMessage = "Only 1 question per page is supported. The survey page contains [0] questions.";

                Assert.Equal(expectedExceptionMessage, ex.Message);
            }
        }

        [Fact]
        public void SurveyPageQuestionsCountIsTwo_ExceptionIsThrown()
        {
            var target = new VoiceXmlGenerator(null);

            try
            {
                target.ToVoiceXmlPageModel(0, "",
                    new Page
                    {
                        Questions = new List<Question>
                        {
                            new InfoQuestion(),
                            new InfoQuestion()
                        }
                    }, 
                    _testSettingsModel, new NameValueCollection());

                Assert.Fail("ArgumentException is expected but is not thrown");
            }
            catch (ArgumentException ex)
            {
                // The ArgumentException is expected
                const string expectedExceptionMessage = "Only 1 question per page is supported. The survey page contains [2] questions.";

                Assert.Equal(expectedExceptionMessage, ex.Message);
            }
        }
    }
}
