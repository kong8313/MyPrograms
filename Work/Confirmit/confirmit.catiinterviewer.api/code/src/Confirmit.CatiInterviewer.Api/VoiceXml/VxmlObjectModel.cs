using System.Collections.Generic;
using System.Xml.Serialization;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    [XmlRoot(ElementName = "vxml", Namespace = "http://www.w3.org/2001/vxml")]
    public class Vxml
    {
        [XmlElement]
        public Form form { get; set; }

        [XmlAttribute]
        public string version { get; set; }

        [XmlAttribute(AttributeName = "xml:lang")]
        public string lang { get; set; }
    }

    public class Form
    {
        [XmlElement]
        public List<Property> property { get; set; }

        [XmlElement]
        public List<Var> var { get; set; }

        [XmlElement]
        public Field field { get; set; }

        [XmlElement]
        public Record record { get; set; }

        [XmlElement]
        public Block block { get; set; }
    }

    public class Property
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlAttribute]
        public string value { get; set; }
    }

    public class Var
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlAttribute]
        public string expr { get; set; }
    }

    public class Oneof
    {
        [XmlElement]
        public List<string> item { get; set; }
    }

    public class Rule
    {
        [XmlElement(ElementName = "one-of")]
        public Oneof oneOf { get; set; }

        [XmlAttribute]
        public string id { get; set; }
    }

    public class Grammar
    {
        [XmlElement]
        public Rule rule { get; set; }

        [XmlAttribute]
        public string type { get; set; }

        [XmlAttribute]
        public string root { get; set; }

        [XmlAttribute]
        public string mode { get; set; }
    }

    public class Prompt
    {
        [XmlElement]
        public Audio audio { get; set; }

        [XmlText]
        public string text { get; set; }
    }

    public class Audio
    {
        [XmlAttribute]
        public string src { get; set; }

        [XmlText]
        public string text { get; set; }
    }

    public class Catch
    {
        [XmlElement]
        public Prompt prompt { get; set; }

        [XmlAttribute]
        public string @event { get; set; }

        [XmlAttribute]
        public string count { get; set; }

        [XmlElement]
        public Submit submit { get; set; }
    }

    public class Submit
    {
        [XmlAttribute]
        public string namelist { get; set; }
    }

    public class Filled
    {
        [XmlElement]
        public Submit submit { get; set; }
    }

    public class Field
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlAttribute]
        public string type { get; set; }

        [XmlElement]
        public Grammar grammar { get; set; }

        [XmlElement]
        public Prompt prompt { get; set; }

        [XmlElement]
        public List<Catch> @catch { get; set; }

        [XmlElement]
        public Filled filled { get; set; }
    }

    public class Record
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlElement]
        public Prompt prompt { get; set; }

        [XmlElement]
        public Filled filled { get; set; }

        [XmlAttribute]
        public string type { get; set; }

        [XmlAttribute]
        public string beep { get; set; }

        [XmlAttribute]
        public string maxtime { get; set; }

        [XmlAttribute]
        public string finalsilence { get; set; }

        [XmlAttribute]
        public string dtmfterm { get; set; }
    }

    public class Block
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlElement]
        public Prompt prompt { get; set; }

        [XmlElement]
        public Submit submit { get; set; }
    }
}