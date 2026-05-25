using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

public class MemoryVoiceXmlService : IVoiceXmlService
{
    public static CallOutcome? Its { get; set; }
    public static string Status { get; set; }
    public VoiceXmlPageModel RenderPage(VoiceXmlPagePostModel model, bool isInitial)
    {
        return new VoiceXmlPageModel()
        {
            IsLastPage = true,
            Its = Its == null ? "" : ((int)Its).ToString(),
            Status = Status
        };
    }

    public KeyValuePair<string, string>[] GetVariablesFromVoiceXml(string voiceXml)
    {
        return [];
    }
}