using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.Api.VoiceXml;
using Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel;
using Newtonsoft.Json;
using Question = Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel.Question;
using Rule = Confirmit.CatiInterviewer.Api.VoiceXml.Rule;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    internal class VoiceXmlGenerator : IVoiceXmlGenerator
    {
        public const string DefaultLanguageId = "9";

        private readonly ISurveyExtraDataSource _surveyExtraDataSource;

        public VoiceXmlGenerator(ISurveyExtraDataSource surveyExtraDataSource)
        {
            _surveyExtraDataSource = surveyExtraDataSource;
        }

        public VoiceXmlPageModel ToVoiceXmlPageModel(int companyId, string projectId, Page surveyPage, SettingsModel settingsModel, NameValueCollection requestVariables)
        {
            ValidateSource(surveyPage);
            
            var systemFieldNames = SystemFieldNames(surveyPage.SystemFields, requestVariables);
            
            var surveyQuestion = surveyPage.Questions[0];
            HtmlDecodeQuestionText(surveyQuestion);
            
            var surveyExtraData = _surveyExtraDataSource.Read(companyId, projectId, surveyQuestion, settingsModel, GetLanguageId(surveyPage.SystemFields));

            StripHtml(surveyQuestion);

            var questionData = ToQuestionData(
                surveyQuestion,
                systemFieldNames,
                surveyExtraData);

            var vxmlObj = new Vxml
            {
                version = "2.1",
                lang = surveyPage.Culture,
                form = new Form
                {
                    property = questionData.Properties,
                    var = SystemFieldsToVarList(surveyPage.SystemFields, requestVariables),
                    field = questionData.Field,
                    record = questionData.Record,
                    block = questionData.Block,
                }
            };

            var result = new VoiceXmlPageModel
            {
                VoiceXml = SerializeToXml(vxmlObj),
                IsLastPage = questionData.IsLastPage
            };

            var name2Value = surveyPage.SystemFields.ToDictionary(x => x.Key);

            if (name2Value.ContainsKey("__catiCallTransferConfiguration"))
            {
                result.TransferConfiguration = JsonConvert.DeserializeObject<CatiCallTransferConfiguration>(name2Value["__catiCallTransferConfiguration"].Value);
            }

            switch (questionData.TelephoneCommandType)
            {
                case TelephoneCommandType.InternalTransfer:
                    result.TransferConfiguration = new CatiCallTransferConfiguration
                    {
                        Type = CatiCallTransferType.InternalWarm,
                        TransferTarget = questionData.TransferResource
                    };
                    break;
                case TelephoneCommandType.ExternalTransfer:
                    result.TransferConfiguration = new CatiCallTransferConfiguration
                    {
                        Type = CatiCallTransferType.ExternalWarm,
                        TransferTarget = questionData.TransferResource
                    };
                    break;
            }

            if (result.IsLastPage)
            {
                result.Its = name2Value["__its"].Value;
                result.Status = name2Value["__statusFinal"].Value;
            }

            return result;
        }

        private string GetLanguageId(List<SystemField> systemFields)
        {
            var langInfoKeyPair = systemFields.FirstOrDefault(x => x.Key == "l");
            if (langInfoKeyPair == null)
            {
                return DefaultLanguageId;
            }

            return langInfoKeyPair.Value;
        }

        private void StripHtml(Question surveyQuestion)
        {
            var firstTagIndex = surveyQuestion.Text.IndexOf('<');

            if (firstTagIndex != -1)
            {
                surveyQuestion.Text = surveyQuestion.Text.Substring(0, firstTagIndex);
            }
        }

        private static void HtmlDecodeQuestionText(Question surveyQuestion)
        {
            surveyQuestion.Text = HttpUtility.HtmlDecode(surveyQuestion.Text);
            if (surveyQuestion.Text == null)
            {
                surveyQuestion.Text = string.Empty;
            }
        }

        internal string SystemFieldNames(IEnumerable<SystemField> systemFields, NameValueCollection requestVariables)
        {
            return string.Join(" ", SystemFieldsToVarList(systemFields, requestVariables).Select(x => x.name));
        }

        private List<Var> SystemFieldsToVarList(IEnumerable<SystemField> systemFields, NameValueCollection requestVariables)
        {
            var result = systemFields.Select(x => new Var { name = x.Key, expr = '\'' + x.Value + '\'' }).ToList();

            string key = "catiinterviewid__";
            if (requestVariables.AllKeys.Contains(key) && result.All(x => x.name != key))
            {
                result.Add(new Var { name = key, expr = '\'' + requestVariables[key] + '\'' });
            }

            return result;
        }

        private string SerializeToXml(Vxml vxmlObj)
        {
            var xmlSerializer = new XmlSerializer(vxmlObj.GetType());

            using (var stringWriter = new Utf8StringWriter())
            {
                var nameSpace = new XmlSerializerNamespaces();
                nameSpace.Add("", "http://www.w3.org/2001/vxml");

                xmlSerializer.Serialize(stringWriter, vxmlObj, nameSpace);
                return stringWriter.ToString();
            }
        }

        private QuestionData ToQuestionData(Question question, string systemFieldNames, SurveyExtraData surveyExtraData)
        {
            SingleQuestion singleQuestion;
            NumericQuestion numericQuestion;
            OpenQuestion openQuestion;
            InfoQuestion infoQuestion;
            Telephone telephoneQuestion;

            if (Downcast(out telephoneQuestion, question))
            {
                return ToTelephoneQuestionData(telephoneQuestion, systemFieldNames, surveyExtraData);
            }

            if (Downcast(out singleQuestion, question))
            {
                return ToSingleQuestionData(singleQuestion, systemFieldNames, surveyExtraData);
            }

            if (Downcast(out numericQuestion, question))
            {
                return ToNumericQuestionData(numericQuestion, systemFieldNames, surveyExtraData);
            }

            if (Downcast(out openQuestion, question))
            {
                return ToOpenQuestionData(openQuestion, systemFieldNames, surveyExtraData);
            }

            if (Downcast(out infoQuestion, question))
            {
                return ToInfoQuestionData(infoQuestion, systemFieldNames, surveyExtraData);
            }

            throw new ArgumentException(string.Format("Question type [{0}] is not supported", question.GetType()));
        }

        private QuestionData ToInfoQuestionData(InfoQuestion infoQuestion, string systemFieldNames, SurveyExtraData surveyExtraData)
        {
            return new QuestionData
            {
                Block = new Block
                {
                    name = infoQuestion.QuestionId,

                    prompt = CreatePrompt(infoQuestion.Text, surveyExtraData.AudioUrl),

                    submit = new Submit
                    {
                        namelist = systemFieldNames
                    }
                },

                IsLastPage = (infoQuestion.QuestionId == "Internal_Finished")
            };
        }

        private QuestionData ToTelephoneQuestionData(Telephone telephoneNode, string systemFieldNames, SurveyExtraData surveyExtraData)
        {
            return new QuestionData
            {
                Block = new Block
                {
                    name = telephoneNode.QuestionId,

                    submit = new Submit
                    {
                        namelist = systemFieldNames
                    }
                },
                TelephoneCommandType = telephoneNode.TelephoneCommandType,
                TransferResource = telephoneNode.TransferResource,
            };
        }

        private QuestionData ToOpenQuestionData(OpenQuestion openQuestion, string systemFieldNames, SurveyExtraData surveyExtraData)
        {
            return new QuestionData
            {
                Properties = new List<Property> { new Property { name = "termchar", value = surveyExtraData.TermChar } },
                Record = new Record
                {
                    name = openQuestion.QuestionId,
                    type = surveyExtraData.RecordType,
                    beep = surveyExtraData.Beep,
                    maxtime = surveyExtraData.MaxTime,
                    finalsilence = surveyExtraData.FinalSilence,
                    dtmfterm = surveyExtraData.DtmfTerm,

                    prompt = CreatePrompt(openQuestion.Text, surveyExtraData.AudioUrl),

                    filled = new Filled
                    {
                        submit = new Submit
                        {
                            namelist = openQuestion.QuestionId + " " + systemFieldNames
                        }
                    }
                }
            };
        }

        private QuestionData ToNumericQuestionData(NumericQuestion numericQuestion, string systemFieldNames, SurveyExtraData surveyExtraData)
        {
            const string events = "nomatch noinput";

            return new QuestionData
            {
                Properties = new List<Property>{ new Property { name = "termchar", value = surveyExtraData.TermChar }},
                Field = new Field
                {
                    name = numericQuestion.QuestionId,
                    type = NumericQuestionTypeAttribute(
                        numericQuestion.LowerLimit, numericQuestion.UpperLimit),

                    prompt = CreatePrompt(numericQuestion.Text, surveyExtraData.AudioUrl),
                    @catch = new List<Catch>
                    {
                        new Catch
                        {
                            @event = events,
                            count = "1",
                            prompt = CreatePrompt(surveyExtraData.WrongInputText, surveyExtraData.WrongInputAudioUrl)
                        },
                        new Catch
                        {
                            @event = events,
                            count = "3",
                            prompt = CreatePrompt(surveyExtraData.WrongInputExitText, surveyExtraData.WrongInputExitAudioUrl),

                            submit = new Submit
                            {
                                namelist = systemFieldNames
                            }
                        }
                    },
                    filled = new Filled
                    {
                        submit = new Submit
                        {
                            namelist = numericQuestion.QuestionId + " " + systemFieldNames
                        }
                    }
                }
            };
        }

        private string NumericQuestionTypeAttribute(double? lowerLimit, double? upperLimit)
        {
            //TODO: only positive integers are currently supported

            var minLength = ((lowerLimit == null) || (lowerLimit < 1))
                ? 1
                : ((int)lowerLimit).ToString(CultureInfo.InvariantCulture).Length;

            var maxLength = ((upperLimit == null) || (upperLimit < 1))
                ? 0
                : ((int)upperLimit).ToString(CultureInfo.InvariantCulture).Length;

            return "digits?minlength=" + minLength + ((maxLength > 0) ? (";maxlength=" + maxLength) : "");
        }

        private QuestionData ToSingleQuestionData(SingleQuestion singleQuestion, string systemFieldNames, SurveyExtraData surveyExtraData)
        {
            const string events = "nomatch noinput";

            return new QuestionData
            {
                Field = new Field
                {
                    name = singleQuestion.QuestionId,
                    grammar = CreateGrammar(singleQuestion.Answers),

                    prompt = CreatePrompt(singleQuestion.Text, surveyExtraData.AudioUrl),
                    @catch = new List<Catch>
                    {
                        new Catch
                        {
                            @event = events,
                            count = "1",
                            prompt = CreatePrompt(surveyExtraData.WrongInputText, surveyExtraData.WrongInputAudioUrl)
                        },
                        new Catch
                        {
                            @event = events,
                            count = "3",
                            prompt = CreatePrompt(surveyExtraData.WrongInputExitText, surveyExtraData.WrongInputExitAudioUrl),

                            submit = new Submit
                            {
                                namelist = systemFieldNames
                            }
                        }
                    },
                    filled = new Filled
                    {
                        submit = new Submit
                        {
                            namelist = singleQuestion.QuestionId + " " + systemFieldNames
                        }
                    }
                }
            };
        }

        private Prompt CreatePrompt(string promptText, string promptAudioUrl)
        {
            if (string.IsNullOrWhiteSpace(promptAudioUrl))
            {
                // No audio available
                return new Prompt
                {
                    text = promptText
                };
            }

            // Audio is available
            return new Prompt
            {
                audio = new Audio
                {
                    src = promptAudioUrl,
                    text = promptText
                }
            };
        }

        private static Grammar CreateGrammar(IEnumerable<Answer> answers)
        {
            const string root = "ROOT";

            return new Grammar
            {
                type = "application/srgs+xml",
                root = root,
                mode = "dtmf",
                rule = new Rule
                {
                    id = root,
                    oneOf = new Oneof
                    {
                        item = answers.Select(x => x.Code).ToList()
                    }
                }
            };
        }

        private void ValidateSource(Page surveyPage)
        {
            if (surveyPage == null)
            {
                throw new ArgumentException("surveyPage is [null].");
            }

            if (surveyPage.Questions == null)
            {
                throw new ArgumentException("surveyPage.Questions is [null].");
            }

            if (surveyPage.Questions.Count != 1)
            {
                // Currently we support only 1 question per page
                throw new ArgumentException(
                    "Only 1 question per page is supported. The survey page contains [" + surveyPage.Questions.Count +
                    "] questions.");
            }
        }


        public static bool Downcast<T>(out T castedObj, object sourceObj) where T : class
        {
            castedObj = sourceObj as T;

            return (castedObj != null);
        }

    }
}
