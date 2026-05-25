using System.Collections.Generic;
using Confirmit.Extensibility.Sdk.SurveyEngine.RenderingModel;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    internal class QuestionData
    {
        public List<Property> Properties { get; set; }
        public Block Block { get; set; }
        public Field Field { get; set; }
        public bool IsLastPage { get; set; }
        public Record Record { get; set; }
        public TelephoneCommandType? TelephoneCommandType { get; set; }
        public string TransferResource { get; set; }
    }
}