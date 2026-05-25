using System.IO;
using System.Text;

namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    internal class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding
        {
            get { return Encoding.UTF8; }
        }
    }
}