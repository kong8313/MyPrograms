using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    public class QuestionHiddenHtmlParser : IQuestionHiddenHtmlParser
    {
        private readonly ILogger<QuestionHiddenHtmlParser> Logger = new Logger<QuestionHiddenHtmlParser>(new LoggerFactory());
        // Expected markup is like as: <DIV id="ivr_hidden" style="DISPLAY: none"> <audio>true</audio></DIV>
        private static readonly Regex DivRegexWithContent = new(@"<\s*div\s+.+?\/div>", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public void Parse(string questionText, SurveyExtraData surveyExtraData)
        {
            Match match = DivRegexWithContent.Match(questionText);

            if (!match.Success)
            {
                return;
            }

            // XML is case sensitive. Case is changed to lower here in order to allow case insensitive input in the survey designer
            var divTag = match.Value.ToLower();

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(IvrHiddenDiv));

                using (TextReader reader = new StringReader(divTag))
                {
                    IvrHiddenDiv ivrHiddenDiv = (IvrHiddenDiv)serializer.Deserialize(reader);

                    if (IdValidated(ivrHiddenDiv))
                    {
                        surveyExtraData.IsAudioAvailable = IsAudioAvailable(ivrHiddenDiv);
                    }
                }

            }
            catch (Exception ex)
            {
                // There are reasons why all exceptions are being swallowed here.
                // 1. The 'IsAudioAvailable' is true by default. And it'll remain true in case of an exception here.
                //    Most likely case why one needs to disable audio is no audio exists. If no audio exists and an exception
                //    occurs here, dialer will try to retrieve the audio with no success and will use the TTS then.
                // 2. We plan to add a validation step in the Survey Engine. Probability of an error here will be significantly 
                //    lower after that.
                Logger.LogWarning("Hidden DIV deserialization failed", ex);
            }
            
        }

        private bool IdValidated(IvrHiddenDiv ivrHiddenDiv)
        {
            const string ivrHiddenDivId = "ivr_hidden";

            return (ivrHiddenDiv.Id == ivrHiddenDivId);
        }

        private bool IsAudioAvailable(IvrHiddenDiv ivrHiddenDiv)
        {
            return ivrHiddenDiv.Audio;
        }
    }
}