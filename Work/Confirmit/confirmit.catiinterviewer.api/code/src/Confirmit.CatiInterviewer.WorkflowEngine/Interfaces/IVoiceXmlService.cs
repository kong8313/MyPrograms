using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

public interface IVoiceXmlService
{
    VoiceXmlPageModel RenderPage(VoiceXmlPagePostModel model, bool isInitial);
    KeyValuePair<string, string>[] GetVariablesFromVoiceXml(string voiceXml);
}