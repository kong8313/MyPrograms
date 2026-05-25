using System.Xml.Serialization;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    [XmlRoot(ElementName = "div")]
    public class IvrHiddenDiv
    {
        [XmlElement(ElementName = "audio")]
        public bool Audio { get; set; }

        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }

        public IvrHiddenDiv()
        {
            // Default values
            Audio = true;
        }
    }
}