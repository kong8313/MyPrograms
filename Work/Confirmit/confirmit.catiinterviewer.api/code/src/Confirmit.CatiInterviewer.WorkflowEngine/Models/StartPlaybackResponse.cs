using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class StartPlaybackResponse : DialerResponse
{
    public int TimeOfPlayingInSeconds { get; set; }

    public StartPlaybackResponse(DialerErrorCode dialerErrorCode) : base(dialerErrorCode)
    {
    }
}