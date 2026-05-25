using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class DialerResponse
{
    public DialerErrorCode DialerErrorCode { get; set; }

    public DialerResponse(DialerErrorCode dialerErrorCode)
    {
        DialerErrorCode = dialerErrorCode;
    }
}